param(
    [Parameter(Mandatory)][string]$MySql,
    [Parameter(Mandatory)][string]$MSBuild
)
# Requires a disposable loopback server and an account allowed to create test databases.
$ErrorActionPreference = 'Stop'
$original = $env:LIBRARY_MYSQL
if (!$original) { throw 'Set LIBRARY_MYSQL for the local test server.' }
$settings = New-Object System.Data.Common.DbConnectionStringBuilder
$settings.set_ConnectionString($original)
$server = $settings.get_Item('Server')
if ($server -ne '127.0.0.1') { throw 'Use a disposable local MySQL server at 127.0.0.1.' }
$port = $settings.get_Item('Port')
$user = $settings.get_Item('Uid')
$oldPassword = $env:MYSQL_PWD
$env:MYSQL_PWD = if ($settings.ContainsKey('Password')) { $settings.get_Item('Password') }
Push-Location (Join-Path $PSScriptRoot '../LibraryManagementSystem')
try {
    foreach ($suite in 'Screens','Checks') {
        $name = 'lms_test_' + [Guid]::NewGuid().ToString('N')
        $env:LIBRARY_MYSQL = $original.TrimEnd(';') + ';Database=' + $name
        $output = 'bin/Test' + $suite
        & $MSBuild LibraryManagementSystem.csproj /nologo /v:minimal /p:UseSharedCompilation=false /p:LegacyDatabaseTests=true "/p:OutputPath=$output/" "/p:StartupObject=$suite" /p:OutputType=Exe "/p:CustomAfterMicrosoftCommonTargets=$PSScriptRoot/Screens.targets"
        if ($LASTEXITCODE) { throw 'Test compilation failed.' }
        Write-Host "Using fresh test database $name"
        foreach ($file in 'schema','seed') {
            $script = (Get-Content "Database/$file.sql" -Raw -Encoding UTF8).Replace('librarymanagementsystem',$name)
            [IO.File]::WriteAllText((Join-Path $PWD "obj/$file.sql"),$script)
            & $MySql --no-defaults "-h$server" "-P$port" "-u$user" --default-character-set=utf8mb4 -e "source obj/$file.sql"
            if ($LASTEXITCODE) { throw 'Database setup failed.' }
        }
        & "./$output/LibraryManagementSystem.exe"
        if ($LASTEXITCODE) { throw "$suite failed." }
    }
}
finally {
    Pop-Location
    $env:LIBRARY_MYSQL = $original
    $env:MYSQL_PWD = $oldPassword
}
