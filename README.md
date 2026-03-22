## Теоретическая часть

### Неявное преобразование (Implicit Conversion)
Преобразование выполняется автоматически компилятором. Возможно только когда расширяется диапазон значений (от меньшего типа к большему).

```csharp
int a = 10;
long b = a;        // int → long (неявно)
double c = a;      // int → double (неявно)
```

### Явное преобразование (Explicit Conversion / Casting)
Требуется указание типа в скобках. Необходимо когда сужается диапазон значений или типы несовместимы автоматически.

```csharp
long x = 100;
int y = (int)x;           // long → int (явно)
double z = 10.5;
int w = (int)z;           // double → int (явно, потеря дробной части)
```

---

## Практические задания

### Задание 1: Неявное преобразование числовых типов
Создайте метод `ImplicitNumericConversion()`, который демонстрирует неявное преобразование:
- `byte` → `short` → `int` → `long` → `float` → `double`
- `char` → `int` → `long` → `double`
- `bool` (через тернарный оператор) → `int`

**Пример вывода:**
```
=== Неявное преобразование ===
byte → short: 255
short → int: 32767
int → long: 2147483647
long → float: 2.14748365E+09
float → double: 3.40282347E+38
char → int: 65 (символ 'A')
```

---

### Задание 3: Преобразование с помощью Convert
Создайте метод `ConvertClassConversion()`, который использует класс `Convert`:
- `Convert.ToInt32()`, `Convert.ToDouble()`, `Convert.ToBoolean()`
- `Convert.ToString()`
- Преобразование строки в числовые типы

**Пример вывода:**
```
=== Преобразование через Convert ===
Convert.ToInt32("123"): 123
Convert.ToDouble("45.67"): 45.67
Convert.ToBoolean(1): True
Convert.ToBoolean(0): False
```

---

### Задание 4: Преобразование с помощью Parse и TryParse
Создайте метод `ParseConversion()`, который демонстрирует:
- `int.Parse()`, `double.Parse()`
- `int.TryParse()`, `double.TryParse()` (с обработкой ошибок)

**Пример вывода:**
```
=== Преобразование через Parse ===
int.Parse("456"): 456
int.TryParse("abc"): False (ошибка преобразования)
double.Parse("78.90"): 78.9
```

---

### Задание 5: Преобразование reference и value типов
Создайте метод `BoxingUnboxing()`, который показывает:
- Boxing (упаковка): value type → object
- Unboxing (распаковка): object → value type

**Пример вывода:**
```
=== Boxing и Unboxing ===
Boxing: int 42 → object
Unboxing: object → int 42
```

---

### Задание 6: Преобразование между совместимыми типами
Создайте метод `CompatibleTypesConversion()`:
- `string` ↔ `DateTime` (через `DateTime.Parse`, `ToString()`)
- `string` ↔ `enum` (через `Enum.Parse`, `ToString()`)
- Массив ↔ строка (через `string.Join`, `string.Split()`)

**Пример вывода:**
```
=== Преобразование совместимых типов ===
DateTime → string: "18.03.2026 14:30:00"
string → DateTime: 18.03.2026 14:30:00
Enum → string: "Monday"
string → Enum: Monday
```

---

## Таблица всех преобразований

Заполните таблицу, указав тип преобразования (неявное/явное/через метод):

| Из типа | В тип | Способ | Пример кода |
|---------|-------|--------|-------------|
| byte | int | Неявное | `int x = byteVal;` |
| double | int | Явное | `int x = (int)doubleVal;` |
| string | int | Convert/Parse | `int x = int.Parse(str);` |
| int | string | ToString | `string s = intVal.ToString();` |
| ... | ... | ... | ... |

---

## Контрольные вопросы

1. В чём разница между неявным и явным преобразованием?
2. Что происходит при явном преобразовании `double` в `int`?
3. Почему `int` → `long` неявное, а `long` → `int` явное?
4. Что такое boxing и unboxing?
5. Когда следует использовать `TryParse` вместо `Parse`?
6. Какие проблемы могут возникнуть при преобразовании с потерей данных?

---

## Требования к выполнению

1. Все методы должны быть реализованы в файле `Program.cs`
2. Каждый метод должен выводить результаты в консоль
3. Добавить комментарии к каждому преобразованию
4. Продемонстрировать работу с переполнением типов
5. Обработать возможные исключения (`FormatException`, `OverflowException`)

---

## Пример структуры решения

```csharp
public class TypeConversionHomework
{
    public static void ImplicitNumericConversion() { }
    public static void ExplicitNumericConversion() { }
    public static void ConvertClassConversion() { }
    public static void ParseConversion() { }
    public static void BoxingUnboxing() { }
    public static void CompatibleTypesConversion() { }
    
    public static void Main(string[] args)
    {
        ImplicitNumericConversion();
        ExplicitNumericConversion();
        ConvertClassConversion();
        ParseConversion();
        BoxingUnboxing();
        CompatibleTypesConversion();
    }
}
```

---
