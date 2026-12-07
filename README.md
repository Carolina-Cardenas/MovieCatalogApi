# MovieCatalogApi

## Reflection

### How does this exercise differ from the previous exercises?

In the previous exercise, my controllers queried the database directly through EF Core. In this exercise, I separated the responsibilities. Controllers receive HTTP requests and return responses. Services organise operations and apply business rules. Repositories query the database or prepare changes, and Unit of Work saves those changes.

### What are the advantages of a layered architecture?

Each part of the application has a clear responsibility. For example, the review limit is checked in the review service, so I know where to find that rule and can test it in isolation. I simulated a movie that had already reached its review limit and verified that the service rejected the next review without asking Unit of Work to save. All four unit test cases passed with `dotnet test MovieApi.slnx`.

### How would you use this architecture in a real project?

I would use it in an appointment booking application. The controller would receive the booking request, the service would check whether the requested time is available, and the repository would read the existing appointments. If the time is available, Unit of Work would save the booking. This would let me test the availability rule without starting the web server or connecting to the database.
