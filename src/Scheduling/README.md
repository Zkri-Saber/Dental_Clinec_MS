# Zaytun Scheduling - Stage 1

Foundation: booking form, appointment list, existing edit/cancel/daily schedule and basic dentist overlap checks. Data is in memory; restarting loses changes. Proposed double-booking scenarios: same dentist overlap reject; back-to-back allow; patient overlap and priority rules will be expanded later.

Windows with .NET 10 SDK: `dotnet restore`, `dotnet build`, `dotnet run --project DentalClinicSystem.csproj`. Fictional data only. Windows build/run not verified here. 
