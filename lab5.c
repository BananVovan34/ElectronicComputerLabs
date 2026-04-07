#include <stdio.h>

int main()
{
    unsigned int result = 0;
    int m;

    printf("Введите m (0-15): ");
    scanf("%d", &m);

    if (m < 0 || m > 15)
    {
        printf("Ошибка! m должно быть от 0 до 15\n");
        return 1;
    }

    __asm
    {
        mov eax, 0        // result = 0
        mov ecx, m        // ecx = m
        add ecx, 16       // смещение в старшие 16 бит

        mov ebx, 1        // создаём число 1
        shl ebx, cl       // сдвигаем 1 на (m+16)

        mov eax, ebx      // записываем в eax
        mov result, eax   // сохраняем результат
    }

    printf("Результат: %u\n", result);
    printf("В шестнадцатеричном виде: 0x%X\n", result);

    return 0;
}