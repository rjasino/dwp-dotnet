# AGENTS.md

## Build / Lint / Test Commands

### .NET Backend (dotnet-backend/)

```bash
# Build
dotnet build dotnet-backend/WebApplication1.sln

# Run (HTTP on :5113, HTTPS on :7181)
dotnet run --project dotnet-backend/WebApplication1.csproj

# Watch mode (auto-restart on file changes)
dotnet watch run --project dotnet-backend/WebApplication1.csproj

# Add a NuGet package
dotnet add dotnet-backend/WebApplication1.csproj package <PackageName>

# Add an EF migration
dotnet ef migrations add <MigrationName> --project dotnet-backend/WebApplication1.csproj

# Apply EF migrations
dotnet ef database update --project dotnet-backend/WebApplication1.csproj
```

### React Frontend (react-frontend/)

```bash
# Install dependencies
npm install --prefix react-frontend

# Dev server (defaults to :5173)
npm run dev --prefix react-frontend

# Build (tsc + vite)
npm run build --prefix react-frontend

# Lint (ESLint)
npm run lint --prefix react-frontend

# Preview production build
npm run preview --prefix react-frontend
```

### Testing

This project currently has **no test projects or test frameworks**. If adding tests:

- **Backend:** Use xUnit.v3 for .NET 8 and up. Convention: create `dotnet-backend/WebApplication1.Tests/` with a reference to `WebApplication1.csproj`.
  - Run all tests: `dotnet test dotnet-backend/WebApplication1.Tests/`
  - Run a single test: `dotnet test dotnet-backend/WebApplication1.Tests/ --filter "FullyQualifiedName~TestName"`
- **Frontend:** Use Vitest. Convention: co-locate `*.test.tsx` files next to components.
  - Run all tests: `npx vitest run --prefix react-frontend`
  - Run a single test: `npx vitest run --prefix react-frontend -- src/path/to/file.test.tsx`

---

## Code Style Guidelines

### .NET Backend

**Project conventions:**

- Target: `net8.0`, SDK: `Microsoft.NET.Sdk.Web`
- Nullable: enabled, ImplicitUsings: enabled
- Framework: ASP.NET Core 8 Web Api with Entity Framework Core + SQL Server

**Namespaces & file structure:**

- Root namespace: `WebApplication1`
- Folders mirror namespaces: `Controllers/`, `Models/`, `DTOs/`, `Services/`, `Repositories/`, `Data/`
- Use file-scoped namespaces (no braces indentation).

**Naming conventions:**

- Classes: `PascalCase` (`GamesController`, `UserService`)
- Interfaces: `I` prefix (`IUserRepository`, `IUserService`)
- Private fields: `_camelCase` with `readonly` where possible (`_context`, `_service`, `_repo`)
- Method parameters: `camelCase`
- Local variables: `camelCase`
- Async methods: no `Async` suffix on controller actions; `Async` suffix is acceptable on Service/Repository methods but **not required**

**Controllers:**

- Inherit from `ControllerBase`
- Decorate with `[ApiController]` and `[Route("api/[controller]")]`
- Constructor injection for dependencies (`private readonly` fields)
- Actions return `async Task<ActionResult<T>>`
- Route template for CRUD: `[HttpGet]`, `[HttpGet("{id}")]`, `[HttpPost]`, `[HttpPut("{id}")]`, `[HttpDelete("{id}")]`
- Use `[FromBody]` on POST/PUT DTO parameters
- Return `Ok()`, `Created()`, `NoContent()`, `NotFound()`, `BadRequest()`, or `StatusCode(int)`
- Map DTOs to models manually (no AutoMapper) in Services layer

**Models (EF Core entities):**

- `public` properties with `{ get; set; }`
- Non-nullable strings: use `required` keyword
- Nullable strings: use `string?`
- Collections: initialize with `[]` (C# 12 collection expression)
- Use data annotations: `[Column]`, `[MaxLength]`, `[EmailAddress]`, `[Phone]`

**Migration (EF Code-First):**

- Use the following command when dealing with migration

```powershell
add-migration <name_of_migration>

update-database

remove-migration <name_of_migration>
```

**DTOs:**

- Suffix: `XxxDto`, `CreateXxxDto`, `UpdateXxxDto`
- `public` properties with `{ get; set; }`
- Use `required` on non-nullable strings
- Use `string?` for optional strings

**Repository pattern:**

- Interface: `I[X]Repository` → `Task<IEnumerable<T>> GetAll()`, `Task<T?> GetById(int id)`, `Task Create(T entity)`, `Task Update(T entity)`, `Task Delete(T entity)`
- Implementation: inject `ApplicationDbContext _context`, use EF Core async methods (`ToListAsync()`, `FindAsync()`, `Add`, `Update`, `Remove` + `SaveChangesAsync()`)

**Service layer:**

- Interface: `I[X]Service` → accepts and returns DTOs
- Implementation: maps between DTOs and Models, delegates to Repository
- Inject repository via constructor as `private readonly`

**Error handling:**

- Services: throw `new Exception("descriptive message")` for not-found cases using `?? throw`
- Controllers: currently minimal error handling; prefer `try/catch` returning `StatusCode(500)` with structured `{ Success, Message, Errors }` object if needed

**Dependency injection:** Register in `Program.cs` with `AddScoped<I,X>()`

### React Frontend

**Project conventions:**

- React 19, TypeScript 6, Vite 8
- `verbatimModuleSyntax: true` (use `import type` for type-only imports)
- Single quotes for imports, semicolons required
- No `.js`/`.jsx` extensions in imports; `.tsx` extensions **are** used (e.g., `import App from './App.tsx'`)

**Component structure:**

- File per component: `ComponentName.tsx`
- Component is a `function ComponentName()` (not arrow function)
- Colocated CSS: `ComponentName.css`
- Default export for the component (`export default ComponentName`)
- Props: define an interface `ComponentNameProps` (exported)

**Naming:**

- Files: `PascalCase.tsx`
- Components: `PascalCase`
- Hooks: `camelCase` starting with `use`
- CSS classes: `kebab-case`
- Event handlers: `onClick`, `onChange` (native), or `handleClick`, `handleSubmit` (custom)

**TypeScript:**

- Strict mode enabled (`noUnusedLocals`, `noUnusedParameters`)
- `erasableSyntaxOnly: true` (no enums, no `namespace`, no `constructor parameter properties`)
- Prefer `interface` over `type` for object shapes
- Use `type` for unions, intersections, and utility types
- No explicit return type annotations on function components (inferred)

**TSX:**

- Use `className` not `class`
- Self-close tags without children: `<img />`
- Prefer `<>...</>` fragments (not `<Fragment>`)

**Imports order:**

1. React / library imports
2. Asset imports (`.svg`, `.png`, etc.)
3. Component imports
4. Style imports (`./ComponentName.css`)

- Group with blank lines between groups
