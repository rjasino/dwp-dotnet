---
name: dotnet-backend
description: This skill provides a .NET backend template for building web applications and APIs using ASP.NET Core.
---

## .NET Code Example

Follow the code example below when updating .NET backend code.

### Program.cs

- Follow the hierarchy of the code example below when updating the `Program.cs` file.

```csharp
// Import dependencies
using Microsoft.EntityFrameworkCore;
// Create a WebApplicationBuilder instance
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();
// Initiate app builder
var app = builder.Build();
// Configure to use services
app.UseAuthorization();
app.MapControllers();
```

### Controllers

- Follow the standard below when creating a new controller.

```csharp
namespace <Application>.<Entity>Controller : ControllerBase
{
    // Inject the service into the controller
    private readonly <Entity>Service _service;

    // Constructor to initialize the service
    public <Entity>Controller(<Entity>Service service)
    {
        _service = service;
    }

    <HTTP_METHOD>
    public async Task<IActionResult> GetAll()
    {
        var entities = await _service.GetAllAsync();
        return Ok(entities);
    }
}
```

### HTTP Methods

- Use the following HTTP methods in your controllers:

#### GET

```csharp
[HttpGet]
public async Task<ActionResult<Entity>> GetAll()
{
  var entity = await _service.GetAll();
  return Ok(entity);
}
```

#### GET with Parameter

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<Entity>> GetById(int id)
{
  var entity = await _service.GetById(id);
  return Ok(entity);
}
```

#### POST

```csharp
[HttpPost]
public async Task<ActionResult> Create([FromBody]Dto dto)
{
  await _service.Create(dto);
  return Created();
}
```

#### PUT

```csharp
[HttpPut("{id}")]
public async Task<ActionResult> Update(int id, [FromBody]Dto dto)
{
  dto.Id = id;
  await _service.Update(dto);
  return NoContent();
}
```

#### DELETE

```csharp
[HttpDelete("{id}")]
public async Task<ActionResult> Delete(int id)
{
  await _service.Delete(id);
  return NoContent();
}
```
