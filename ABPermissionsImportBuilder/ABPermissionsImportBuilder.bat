@echo off

rem load config
call ABPermissionsImportBuilder.config.bat

rem run backup
..\..\..\..\ABPermissions\ABPermissionsImportBuilder\bin\Debug\ABPermissionsImportBuilder.exe -o="%output%" -f="%assembly%" -c="%class%" -m="%method%" -o="%output%" -f="%assembly%" -c="%class%" -m="%method%"

exit
