# Звіт з практичної роботи №8
**Тема:** Виняткові ситуації в C#. Власні класи винятків  
**Виконав:** Степовий А. О.  
**Варіант:** 10 — TryParse-обгортка та безпечний масовий імпорт студентів  
**Посилання на репозиторій:** https://github.com/artwszw1/Praktychna_8_Stepoviy_A_O

---

## Відповіді на завдання звіту

### 1. Що таке виняткова ситуація (Exception)? Яка їх роль у C#?

**Виняткова ситуація (Exception)** — це подія, що виникає під час виконання програми та порушує нормальний потік її виконання. У C# реалізована через механізм `throw`/`try`/`catch`/`finally`.

Роль механізму виняткових ситуацій:
- **Відокремлення логіки обробки помилок** від основного коду
- **Передача інформації про помилку** вгору по стеку викликів
- **Гарантоване виконання очищення** через блок `finally`
- **Типізація помилок** — різні винятки для різних ситуацій

---

### 2. Ієрархія класів винятків у вашому проекті

```
Exception
└── StudentException                    ← базовий для всього домену
    ├── InvalidStudentNameException     ← некоректне ПІБ
    ├── InvalidRecordBookException      ← некоректна залікова
    ├── InvalidDateOfBirthException     ← некоректна дата
    ├── GradeOutOfRangeException        ← оцінка поза [0;100]
    ├── StudentAlreadyExistsException   ← дублікат залікової
    ├── StudentNotFoundException        ← студент не знайдений
    ├── GroupCapacityExceededException  ← група переповнена
    └── DataFileException               ← помилка файлу
```

---

### 3. Різниця між throw та throw ex. Де ви використали кожен варіант?

- **`throw;`** — перекидає поточний виняток зберігаючи оригінальний стек викликів (stack trace). Використовується у `catch`-блоку, коли потрібно доповнити логіку, але зберегти оригінальну інформацію.
- **`throw ex;`** — кидає новий виняток, **скидаючи** оригінальний стек викликів. Корисне лише для загортання в новий тип.
- **`throw new CustomException("...", ex);`** — загортає оригінальний виняток у власний, зберігаючи причину через `InnerException`.

У `StudentGroup.LoadFromFile()`:
```csharp
catch (StudentException) { throw; }          // зберігаємо StudentException незмінним
catch (Exception ex)
{
    throw new DataFileException(path, ex);   // загортаємо системні помилки в DataFileException
}
```

---

### 4. Для чого потрібен блок finally? Наведіть приклад.

Блок `finally` виконується **завжди** — незалежно від того, чи виник виняток. Використовується для гарантованого звільнення ресурсів (файли, підключення до БД, м'ютекси).

```csharp
StreamReader? reader = null;
try
{
    reader = new StreamReader("data.txt");
    var content = reader.ReadToEnd();
    ProcessData(content);
}
catch (IOException ex)
{
    Console.WriteLine($"Помилка читання: {ex.Message}");
}
finally
{
    reader?.Close();  // виконається завжди, навіть при винятку
}
```

У сучасному C# перевагу надають `using`-блоку, який реалізує аналогічний механізм через `IDisposable`.

---

### 5. Що таке фільтри винятків (when)? Де ви їх використали?

**Фільтри винятків (`when`)** — дозволяють додавати умову до `catch`-блоку. Виняток перехоплюється лише якщо умова `when` істинна.

```csharp
catch (Exception ex) when (ex is not StudentException)
{
    throw new DataFileException(path, ex);
}
```

Переваги перед `if` у `catch`:
- При хибній умові стек викликів **не розгортається** (unwind), що дозволяє налагоджувачу побачити оригінальне місце помилки.

---

### 6. Поясніть реалізацію Варіанту 10 — TryParse-обгортка.

**SafeStudentParser** реалізує шаблон `TryParse`:

```csharp
public static (Student? Student, string? Error) TryParseStudent(
    string fullName, string recordBook, string dobStr, string email, string enrollStr)
{
    try
    {
        if (!DateTime.TryParse(dobStr, out var dob))
            return (null, $"Неможливо розпізнати дату: '{dobStr}'");
        
        var student = new Student(fullName, recordBook, dob, email, DateTime.Parse(enrollStr));
        return (student, null);
    }
    catch (StudentException ex)
    {
        return (null, ex.Message);
    }
}
```

Метод `BulkImport()` використовує цю обгортку для масового імпорту, накопичуючи помилки без зупинки:
- `StudentAlreadyExistsException` → записує помилку, продовжує
- `GroupCapacityExceededException` → зупиняє імпорт (група повна)

---

### 7. Які труднощі виникали? Як вирішували?

1. **Нескінченна рекурсія при перевірці null**: при виклику `FindStudent(null)` виникала NullReferenceException замість StudentNotFoundException. Вирішено через `ArgumentNullException.ThrowIfNull()` перед логікою методу.
2. **Збереження InnerException**: при загортанні системних IO-помилок у `DataFileException` обов'язково передаємо оригінальний виняток через конструктор `(message, innerException)`, щоб не втратити деталі помилки.
3. **Порядок catch-блоків**: специфічніші винятки завжди повинні йти перед загальними (наприклад, `StudentNotFoundException` перед `StudentException`), інакше компілятор видає попередження.

---

### 8. Що нового ви дізналися?

- Освоїв побудову власної ієрархії класів винятків від базового `StudentException`.
- Зрозумів різницю між `throw` та `throw ex` і коли кожен варіант доцільний.
- Навчився використовувати фільтри `when` для тонкого управління перехопленням.
- Реалізував шаблон `TryParse` та `BulkImport` для безпечного масового опрацювання даних.
- Закріпив використання `finally` та `using` для гарантованого звільнення ресурсів.

---

## Git-історія та коміти

```
*   Merge branch 'develop' into main (tag v8.0)
|\
| *   Merge branch 'feature/variant-10' into develop
| |\
| | * feat: Implement SafeStudentParser with TryParse and BulkImport (Variant 10)
| |/
| *   Merge branch 'feature/menu-exceptions' into develop
| |\
| | * feat: Integrate exception handling demos into console menu
| |/
| *   Merge branch 'feature/group-validation' into develop
| |\
| | * feat: Add exception-based validation to StudentGroup (AddStudent, RemoveStudent, FindStudent)
| |/
| *   Merge branch 'feature/custom-exceptions' into develop
| |\
| | * feat: Implement 8 custom exception classes (StudentException hierarchy)
| |/
| * feat: Add base Student, GradeJournal classes with exception validation
|/
* Initial commit: Set up project structure
```
