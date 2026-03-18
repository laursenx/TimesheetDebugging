# Bug Report - Timesheet Debugging Challenge

## Before I started

When I first opened the project it didn't even compile. There was a build error in `TimeEntryService.cs` so I couldn't run any of the 9 tests. After fixing everything the project builds fine and all 12 tests pass (I also added some new ones).

| | Before | After |
|---|---|---|
| Build | Fails (CS0201) | Works |
| Tests passed | 0 / 9 | 12 / 12 |

---

## FX-01 - Week number is calculated wrong

### Symptom
Dates near month changes end up in the wrong week. April 30 and May 1 are put in different weeks even though they are Thursday and Friday in the same week.

### Cause
`WeekCalculator.cs` uses the formula `((date.Day - 1) / 7) + 1` which just looks at what day of the month it is. It doesn't care about what weekday it actually is. April 30 gives "week 5" and May 1 gives "week 1" because the day number resets. In reality both are in ISO week 18.

### Fix
Replaced the formula with `ISOWeek.GetWeekOfYear()` which is the built-in .NET method for ISO 8601 week numbers.

### Test
- `Datoer_paa_tvaers_af_maanedsskifte_skal_vaere_i_samme_arbejdsuge` - checks that April 30 and May 1 give the same week number.
- `ISO_ugenummer_skal_beregnes_korrekt_for_kendte_datoer` - checks that known dates return the right ISO week (18 and 19).

---

## FX-02 - Inactive employees can register time (+ build error)

### Symptom
The project won't build at all. There's a CS0201 error on line 28 in `TimeEntryService.cs`. Also inactive employees like Clara Hansen can create time entries without any error.

### Cause
Two problems in the `Create()` method:

1. The line `_projectRepository.GetById(projectId) ?? throw new InvalidOperationException(...)` is missing `var project = ` at the start. In C# you can't just have `a ?? b` floating on its own, the compiler needs you to do something with the result. Looks like someone deleted the variable by accident.

2. There's no check on `employee.IsActive`. The code grabs the employee from the repo but never looks at whether they're active or not. So even someone who quit the company can still log hours.

### Fix
Added `var project = ` so it compiles, and added `if (!employee.IsActive) throw ...` right after fetching the employee.

### Test
- `Inaktiv_medarbejder_maa_ikke_oprette_tidsregistrering` - tries to create an entry as Clara (inactive) and expects it to fail.
- `Aktiv_medarbejder_kan_oprette_tidsregistrering` - makes sure active employees can still create entries normally.

---

## FX-03 - Approved entries can still be changed

### Symptom
You can change the hours on an entry that has already been approved. Entry4 in the seed data is approved but `UpdateHours()` lets you edit it anyway.

### Cause
`UpdateHours()` in `TimeEntry.cs` checks if hours are negative or over 24 but it never looks at the status. The rule is that approved hours can't be changed because they're used for payroll and billing.

### Fix
Added a check at the top of `UpdateHours()`: if the status is `Approved`, throw an exception. I put it before the other checks so it's the first thing that runs.

### Test
- `Godkendt_registrering_maa_ikke_aendres` - calls `UpdateHours()` on Entry4 (which is approved) and expects an exception.

---

## FX-04 - Weekly total counts entries instead of summing hours

### Symptom
When a week gets approved the total shows a really low number. Anna has 19.5 hours across 3 entries but the system says 3.

### Cause
In `ApprovalService.cs` it says `TotalHours = entries.Count` instead of `entries.Sum(e => e.Hours)`. So it counts how many entries there are (3) instead of adding up the hours (7.5 + 8 + 4 = 19.5). Classic mistake.

This would mess up everything - payroll, overtime, billing - all based on entry count instead of actual hours.

### Fix
Changed `entries.Count` to `entries.Sum(e => e.Hours)`.

### Test
- `Godkendelse_af_uge_skal_summere_timer_ikke_antal_registreringer` - approves Anna's week 18 and checks the total is 19.5.

---

## FX-05 - Empty weeks can be approved

### Symptom
You can approve a week that has no entries in it. The business rules say you shouldn't be able to do that.

### Cause
`Approve()` in `WeeklyTimesheet.cs` checks `if (TotalHours < 0)` which catches negative hours but not zero. When a week is empty the total is 0, and `0 < 0` is false, so it just goes through.

### Fix
Changed `<` to `<=` so zero is also rejected.

### Test
- `Tom_uge_maa_ikke_godkendes` - tries to approve week 99 (no entries exist for it) and expects an exception.

---

## FX-06 - Billable report includes internal projects

### Symptom
The billable hours report for May shows 44 hours when it should show 40. The extra 4 hours are from an internal training project that shouldn't be billed to anyone.

### Cause
`GetApprovedBillableEntries()` in `InMemoryTimeEntryRepository.cs` filters on status and date but never checks if the project is actually billable. The method name says "Billable" but it really just returns everything that's approved.

The repository already has a `_projects` list with `IsBillable` on it, it's just not being used. Anna's Entry3 (4 hours of internal training where `IsBillable = false`) gets included even though it's not billable.

### Fix
Before filtering entries I grab all billable project IDs into a `HashSet`, then I only include entries where the project ID is in that set.

### Test
- `Fakturerbar_rapport_skal_ekskludere_interne_projekter` - checks that approved billable hours in May = 40 (10 + 10 + 20), without the 4 internal hours.

---

## FX-07 - Repository filtering has the same broken week formula

### Symptom
Even after fixing the WeekCalculator (FX-01), you still can't fetch entries by week properly. Querying week 18 for Anna returns nothing.

### Cause
`GetEntriesForEmployeeAndWeek()` in `InMemoryTimeEntryRepository.cs` uses the exact same broken formula `((x.WorkDate.Day - 1) / 7) + 1` as the old WeekCalculator. So you fixed the calculator but the data layer still filters wrong.

For Anna in week 18: Entry1 (Apr 30) gets pseudo-week 5, Entry2 (May 1) gets pseudo-week 1, Entry3 (May 2) gets pseudo-week 1. None of them match 18 so you get an empty result.

### Fix
Replaced the formula with `ISOWeek.GetWeekOfYear()` same as in FX-01.

### Test
Covered by `Godkendelse_af_uge_skal_summere_timer_ikke_antal_registreringer` and `Ugentlig_overtid_skal_beregnes_fra_samlet_ugetimer` since both of those depend on the repository returning the right entries for a given week.

---

## FX-08 - Overtime calculated per entry instead of per week

### Symptom
Overtime is always 0 no matter how many hours someone works.

### Cause
In `ReportingService.cs` the code looks at each entry individually and checks if `Hours > 37`. But overtime should be based on the week total, not individual entries.

For Bo in week 19:
- Entry4: 10 hours, is 10 > 37? No
- Entry5: 10 hours, is 10 > 37? No
- Entry6: 20 hours, is 20 > 37? No
- Result: 0 overtime

But the real total is 10 + 10 + 20 = 40, and 40 - 37 = 3 hours overtime.

Also, since a single entry can never be more than 24 hours (because of the validation in FX-03), the condition `Hours > 37` can literally never be true. So no one would ever get overtime.

### Fix
Changed the logic to first sum all hours for the week and then do `Math.Max(0, total - 37)`. The `Math.Max` part just makes sure it doesn't go below 0 when someone works less than 37 hours.

### Test
- `Ugentlig_overtid_skal_beregnes_fra_samlet_ugetimer` - Bo in week 19 should have 3 hours overtime (40 - 37).
- `Ingen_overtid_naar_timer_er_under_37` - Anna in week 18 (19.5 hours) should have 0 overtime.

---

## Bugs in the existing tests

I also found 4 tests that had wrong expected values:

| Test | Old value | Correct value | What was wrong |
|---|---|---|---|
| `Approving_a_week_should_sum_hours` | `weekNumber = 5` | `weekNumber = 18` | Used the pseudo-week number. After fixing to ISO weeks, Anna's entries are in week 18 |
| `Billable_report_should_exclude_internal_projects` | expected `38` | expected `40` | Just wrong math. 10 + 10 + 20 = 40, not 38 |
| `Weekly_overtime` | `weekNumber = 1` | `weekNumber = 19` | Same pseudo-week problem. Bo's entries are in ISO week 19 |
| `Approved_billable_hours_for_may_should_be_42` | expected `42` | removed | Was marked as intentionally wrong in the code and was a duplicate of the other billable test |

I rewrote all the tests with Danish names and the correct values.
