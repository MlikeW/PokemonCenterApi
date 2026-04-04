# PokemonCenterApi
## Test Assignment
API: https://petstore.swagger.io/
Task: Set up a test framework and automate three endpoints for the Pet entity:

1. POST /pet
2. GET /pet/{petId}
3. DELETE /pet/{petId}
Implement a few tests for each endpoint above. It is up to you to decide which exact scenarios to cover based on your experience.

## Requirements:
The code should demonstrate your approach to automation architecture and clean code.
Implementation of BDD through Reqnroll.
Deliverable: a link to a GitHub/GitLab repository with automated tests
Duration: try not to spend more than ~2hrs on this.

## Feedback
The candidate’s quality in both technical and test scenarios were lacking what we expected from a minimum standard.
Test cases were simple and did not provide any effective reasonable tests.
Use of global context objects was confusing.
Lack of block control which we deem as necessary for these types of tests.

## Project descriptiom
BDD API test automation suite for the [Swagger Petstore](https://petstore.swagger.io) REST API, built with .NET 10, Reqnroll, and NUnit.

## Tech Stack

| Concern | Library |
|---|---|
| Test framework | NUnit 4 |
| BDD layer | Reqnroll 3.3 |
| HTTP client | `System.Net.Http.HttpClient` |
| Assertions | NUnit constraints (`Assert.That`) |
| Configuration | `appsettings.json` |
| Target | .NET 10 |

## Project Structure

```
PokemonCenterApi/
├── Endpoints/                        # One class per API endpoint
│   ├── BaseEndpoint.cs               # Shared route + ApiClient wiring
│   ├── CreatePokemonEndpoint.cs      # POST /pet
│   ├── GetPokemonEndpoint.cs         # GET  /pet/{id}
│   ├── DeletePokemonEndpoint.cs      # DELETE /pet/{id}
│   └── Models/                       # Request / response DTOs
├── Features/
│   ├── PokemonCenterInteraction.feature
│   ├── Hooks/
│   │   └── Hook.cs                   # AfterScenario cleanup
│   └── StepDefinitions/
│       ├── PokemonStepDefinitions.cs
│       └── Context/                  # Reqnroll-injected shared state
│           ├── PokemonContext.cs     # Pokemon name → id map + last responses
│           ├── ResponseContext.cs    # Last raw HTTP response
│           └── CreatedEntities.cs   # IDs to clean up after each scenario
└── Helpers/
    ├── ApiClientUtilities/
    │   └── ApiClient.cs             # Thin HttpClient wrapper (Get/Post/Delete)
    └── Config/
        └── AppConfig.cs             # Reads appsettings.json
```

## Configuration

`appsettings.json` is copied to the output directory on build.

## Test Scenarios

| Scenario | Endpoint | Type |
|---|---|---|
| Created pokemon name matches the POST response body | `POST /pet` | Response body |
| Add pokemon and retrieve it by id | `POST` + `GET` | Happy path |
| Delete an existing pokemon | `DELETE /pet/{id}` | Happy path |
| Retrieve a deleted pokemon returns not found | `GET /pet/{id}` | Negative |
| Two pokemon with the same name can be added | `POST /pet` | Edge case |
| Get a pokemon that was never added returns not found | `GET /pet/{id}` | Negative |
| Delete an already deleted pokemon returns not found | `DELETE /pet/{id}` | Negative |
| Add pokemon with various names and retrieve by id *(outline × 3)* | `POST` + `GET` | Data-driven |
| Multiple pokemon are tracked independently by name | `POST` + `GET` | Isolation |
| Deleted pokemon cannot be retrieved *(outline × 2)* | `DELETE` + `GET` | Data-driven negative |

## Architecture Notes

- **Endpoint classes** wrap a single route and expose typed methods — steps never call `ApiClient` directly.
- **`ApiClient`** stores every raw response in `ResponseContext` before deserialising, so status code and headers are always available to assertion steps regardless of the response shape.
- **`PokemonContext`** holds the name → id dictionary and the last deserialized responses (`LastCreatedPokemon`, `LastFetchedPokemon`, `LastAbsentResponse`), keeping step methods free of JSON logic.
- **`CreatedEntities`** is a `HashSet<int>` tracked across steps and flushed in `AfterScenario`, ensuring no test data leaks between scenarios.
- **Generic `GetById<T>`** on `GetPokemonEndpoint` lets the same endpoint call deserialize into either `PokemonModel` (200) or `PokemonAbsentModel` (404) depending on the step context.
