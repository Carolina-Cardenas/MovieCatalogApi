# MovieCatalogApi

## Reflection

### How does this exercise differ from the previous exercises?

In the previous exercise, my controllers queried the database directly through EF Core. In this exercise, I separated the responsibilities. Controllers receive HTTP requests and return responses. Services organise operations and apply business rules. Repositories query the database or prepare changes, and Unit of Work saves those changes.

### What are the advantages of a layered architecture?

Each part of the application has a clear responsibility. For example, the review limit is checked in the review service, so I know where to find that rule and can test it in isolation. I simulated a movie that had already reached its review limit and verified that the service rejected the next review without asking Unit of Work to save. All four unit test cases passed with `dotnet test MovieApi.slnx`.

### How would you use this architecture in a real project?

I would use it in an appointment booking application. The controller would receive the booking request, the service would check whether the requested time is available, and the repository would read the existing appointments. If the time is available, Unit of Work would save the booking. This would let me test the availability rule without starting the web server or connecting to the database.


## API documentation

The API is documented with XML comments (`///`) on the controllers, actions and DTOs. The compiler turns them into XML files, and Swagger UI reads those files and shows them.

### Run the API

```bash
dotnet run --project src/MovieApi --launch-profile https
```

Then open `https://localhost:7020/swagger`.

### What you will see

- A version selector with **Movie API v1** and **Movie API v2**.
- For every endpoint: a summary, remarks, parameter descriptions and the possible response codes (200, 201, 204, 400, 404, 409).
- In the **Schemas** section: a description of every property of the request and response models.

### How it works

1. `Directory.Build.props` sets `GenerateDocumentationFile` to `true` for all projects and hides warning CS1591 (missing XML comment).
2. `Program.cs` calls `AddSwaggerGen` and loads the XML file of every `Movie*` project with `IncludeXmlComments`. The controllers live in `Movie.Presentation` and the DTOs in `Movie.Core`, so one XML file is not enough.
3. `[ProducesResponseType]` and `<response>` tags describe the status codes of each endpoint.

### Run the tests

```bash
dotnet test MovieApi.slnx
```
