


[1] scan diff --> create Migration script (cs)
dotnet ef migrations add {MigrationName}

// we are at the DcaBots.Data project
dotnet ef migrations add {MigrationName} -s ../DcaBots.Apis

// if we are at the DcaBots.Apis project
dotnet ef migrations add {MigrationName} -p ../DcaBots.Data


[2] convert Migration script -> SQL -> execute DB
// Idempotent
dotnet ef database update 


