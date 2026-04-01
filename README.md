WPF приложение для добавления переменных среды. 

Просмотреть все можно в cmd через команду set или echo %VARIABLE_NAME%

Удалить ненужные: "reg delete HKCU\Environment /v VARIABLE_NAME /f", может потребоваться перезапуск
