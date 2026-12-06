```mermaid
flowchart TD
    A["1. Program.cs — Tələbəni göndərir (await)"] --> B["2. StudentService — Ad, Email, GPA yoxlayır"]
    B -->|Səhvdirsə| X["Xəta mesajı yazılır və dayanır"]
    B -->|Düzdürsə| C["3. JsonRepository — Köhnə faylı oxuyur (⏳ await)"]
    C --> D["4. JsonRepository — Yeni Id verir və siyahıya əlavə edir"]
    D --> E["5. JsonRepository — students.json faylına yazır (⏳ await)"]
    E --> F["6. StudentService — Ekrana 'Əlavə olundu' yazır"]
    F --> G["7. Program.cs — Hazırdır! Növbəti tələbəyə keçir"]
```
