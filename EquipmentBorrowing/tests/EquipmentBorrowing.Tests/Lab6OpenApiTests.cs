using System.Text.Json;

namespace EquipmentBorrowing.Tests;

public sealed class Lab6OpenApiTests
{
    [Fact]
    public async Task PublishedContractMatchesTheSixteenLab5Operations()
    {
        await using var scenario = await Lab6Scenario.StartAsync();
        using var document = await scenario.GetJsonAsync<JsonDocument>("/openapi/v1.json");
        var paths = document.RootElement.GetProperty("paths");
        var expected = new (string Method, string Path, string[] Statuses)[]
        {
            ("get", "equipment", ["200", "400", "500"]),
            ("get", "students", ["200", "400", "500"]),
            ("get", "students/{id}", ["200", "404", "500"]),
            ("post", "students", ["201", "400", "409", "500"]),
            ("put", "students/{id}", ["200", "400", "404", "409", "500"]),
            ("patch", "students/{id}/eligibility", ["200", "400", "404", "500"]),
            ("get", "equipment/{id}", ["200", "404", "500"]),
            ("post", "equipment", ["201", "400", "409", "500"]),
            ("put", "equipment/{id}", ["200", "400", "404", "409", "500"]),
            ("post", "borrowings", ["201", "400", "404", "409", "500"]),
            ("post", "checkout-requests", ["201", "400", "404", "409", "500"]),
            ("post", "borrowings/{id}/return", ["200", "400", "404", "409", "500"]),
            ("get", "borrowings/{id}", ["200", "404", "500"]),
            ("get", "borrowings", ["200", "400", "500"]),
            ("get", "students/{id}/borrowings", ["200", "404", "500"]),
            ("get", "equipment/{id}/borrowings", ["200", "404", "500"])
        };

        var actual = paths.EnumerateObject().SelectMany(path => path.Value.EnumerateObject()
            .Where(operation => operation.Name is "get" or "post" or "put" or "patch" or "delete" or "head" or "options" or "trace")
            .Select(operation => (operation.Name, path.Name)));
        Assert.Equal(expected.Select(operation => (operation.Method, "/api/v1/" + operation.Path)).Order(),
            actual.Order());

        foreach (var (method, path, statuses) in expected)
        {
            var operation = paths.GetProperty("/api/v1/" + path).GetProperty(method);
            var responses = operation.GetProperty("responses");
            Assert.Equal(statuses.Order(), responses.EnumerateObject().Select(response => response.Name).Order());
            foreach (var status in statuses)
                _ = responses.GetProperty(status).GetProperty("content").GetProperty("application/json").GetProperty("schema");
        }

        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");
        AssertFields("ApiError", "code", "message");
        AssertFields("StudentResponse", "id", "studentNumber", "fullName", "contact", "isEligible");
        AssertFields("EquipmentResponse", "id", "equipmentCode", "name", "description", "isAvailable");
        AssertFields("BorrowingResponse", "id", "studentId", "equipmentId", "borrowedDate",
            "expectedReturnDate", "returnedDate", "status", "studentNumber", "studentName", "equipmentCode", "equipmentName");
        AssertFields("CheckoutResponse", "borrowings");
        AssertFields("StudentWrite", "studentNumber", "fullName", "contact");
        AssertFields("EquipmentWrite", "equipmentCode", "name", "description");
        AssertFields("EligibilityWrite", "isEligible");
        AssertFields("BorrowWrite", "studentId", "equipmentId", "expectedReturnDate");
        AssertFields("CheckoutWrite", "studentId", "equipmentIds", "expectedReturnDate");

        void AssertFields(string schema, params string[] fields) =>
            Assert.Equal(fields.Order(), schemas.GetProperty(schema).GetProperty("properties")
                .EnumerateObject().Select(field => field.Name).Order());
    }
}
