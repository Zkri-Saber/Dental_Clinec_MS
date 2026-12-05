# Auditing a new appointment

## Goal
A supervisor can look up an appointment and see who booked it and when.

## Shared example
A receptionist books appointment APT-001 for fictional patient DEMO-001
with dentist D-01 and chair C-01 from 09:00 to 09:30.

## Aland's tasks
- [ ] Write one sample audit entry for APT-001. Include the appointment ID,
      action (AppointmentCreated), receptionist's user ID, time saved, and outcome.
- [ ] Explain how the supervisor searches for APT-001 and verifies that
      the successful booking produced exactly one AppointmentCreated entry.
- [ ] Explain the difference between the time the receptionist saved the
      booking and the time the patient is scheduled to visit.
- [ ] Use Zaytun's overlapping request from 09:15 to 09:45. Explain how to
      verify that the rejected request produced zero successful creation entries
      and that the original entry for APT-001 is still present.
