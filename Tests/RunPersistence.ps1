# Run with PowerShell 7. Uses a disposable server, never the installed service.
param(
    [string]$bin = 'C:\Program Files\MySQL\MySQL Server 8.0\bin',
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe',
    [string]$CatalogCsv = ''
)
$ErrorActionPreference = 'Stop'
$oldPassword = $env:MYSQL_PWD
$oldConnection = $env:LIBRARY_MYSQL
if ($CatalogCsv) { $CatalogCsv = (Resolve-Path -LiteralPath $CatalogCsv).Path }
Push-Location (Join-Path $PSScriptRoot '..')
try {
    & $MSBuild LibraryManagementSystem/LibraryManagementSystem.csproj /nologo /v:minimal /p:Configuration=Preview /p:UseSharedCompilation=false /p:OutputPath=bin/PersistenceSmoke/ /p:StartupObject=PersistenceSmoke /p:OutputType=Exe "/p:CustomAfterMicrosoftCommonTargets=$PSScriptRoot/Screens.targets"
    if ($LASTEXITCODE) { throw 'Test compilation failed.' }
    $key="lms"+[guid]::NewGuid().ToString("N")
    $dir=Join-Path $env:TEMP $key
    New-Item -ItemType Directory -Path $dir | Out-Null
    $arg=@('--no-defaults',"--datadir=$dir",'--mysqlx=OFF','--innodb-buffer-pool-size=48M','--innodb-redo-log-capacity=64M','--performance-schema=OFF')
    & "$bin\mysqld.exe" @arg --initialize-insecure --console
    if($LASTEXITCODE){throw 'init failed'}
    $port=Get-Random -Minimum 41000 -Maximum 49000
    $secret=[guid]::NewGuid().ToString("N")
    "ALTER USER 'root'@'localhost' IDENTIFIED BY '$secret';" | Set-Content "$dir\init.sql" -Encoding ascii
    $proc=Start-Process "$bin\mysqld.exe" -WindowStyle Hidden -ArgumentList ($arg+@('--bind-address=127.0.0.1',"--port=$port","--init-file=$dir\init.sql",'--console')) -PassThru -RedirectStandardError "$dir\server.txt"
    $client=@('--no-defaults','--protocol=TCP','--ssl-mode=REQUIRED','-h127.0.0.1',"-P$port",'-uroot','--default-character-set=utf8mb4')
    $env:MYSQL_PWD=$secret
    try {
    Start-Sleep -Seconds 5
    if($proc.HasExited){Get-Content "$dir\server.txt";throw 'startup failed'}
    $schema=(Resolve-Path LibraryManagementSystem/Database/schema_v2.sql).Path.Replace('\','/')
    $seed=(Resolve-Path LibraryManagementSystem/Database/seed_v2.sql).Path.Replace('\','/')
    $name="lms_test_"+$key
    $schemaText=(Get-Content $schema -Encoding utf8 -Raw).Replace("librarymanagementsystem",$name)
    $seedText=(Get-Content $seed -Encoding utf8 -Raw).Replace("librarymanagementsystem",$name)
    $testPassword=[guid]::NewGuid().ToString('N')
    $sql=@"
    CREATE DATABASE $name;
    $schemaText
    INSERT INTO MemberType (member_type_id,type_name,max_loans,loan_days,max_renewals,can_reserve,pickup_days,daily_fine,fine_cap,allowed_balance) VALUES(20,'Faculty',10,30,3,1,1,2,500,0);
    INSERT INTO Member VALUES(31,'146134',20,'R. Torres','r.torres.146134.tc@umindanao.edu.ph',NULL,NULL,CURDATE(),CURDATE()+INTERVAL 1 YEAR,'Active');
    INSERT INTO UserAccount VALUES(41,NULL,'146096','s.ochavillo.146096.tc@umindanao.edu.ph','S','unused','Librarian',1,1),(42,NULL,'146068','j.landim.146068.tc@umindanao.edu.ph','J','unused','Library Staff',1,1),(43,31,'146134','r.torres.146134.tc@umindanao.edu.ph','R','unused','Library Member',1,1);
    $seedText
    UPDATE UserAccount SET must_change=0,password_hash=(SELECT hash FROM (SELECT MAX(password_hash) hash FROM UserAccount WHERE um_id='146101') demo) WHERE account_id=41;
    CREATE USER 'desk_test'@'localhost' IDENTIFIED BY '$testPassword' REQUIRE SSL;
    GRANT SELECT,INSERT,UPDATE ON $name.* TO 'desk_test'@'localhost';
    GRANT DELETE ON $name.TitleCredit TO 'desk_test'@'localhost';
"@
    $sql | & "$bin\mysql.exe" @client | Out-Null
    if($LASTEXITCODE){throw 'schema failed'}
    $env:LIBRARY_MYSQL="Server=127.0.0.1;Port=$port;User ID=desk_test;Password=$testPassword;Database=$name;SslMode=Required;Pooling=false"
    & ./LibraryManagementSystem/bin/PersistenceSmoke/LibraryManagementSystem.exe write $CatalogCsv
    if($LASTEXITCODE){throw 'write failed'}
    & ./LibraryManagementSystem/bin/PersistenceSmoke/LibraryManagementSystem.exe read $CatalogCsv
    if($LASTEXITCODE){throw 'test failed'}
    } finally {
    if(!$proc.HasExited){& "$bin\mysqladmin.exe" @client shutdown; $proc.WaitForExit(10000) | Out-Null}
    if($proc.HasExited -and (Resolve-Path $dir).Path -eq (Join-Path $env:TEMP $key) -and $key -match '^lms[a-f0-9]{32}$'){Remove-Item -LiteralPath $dir -Recurse -Force}
    }
} finally {
    $env:MYSQL_PWD = $oldPassword
    $env:LIBRARY_MYSQL = $oldConnection
    Pop-Location
}
