using System.Text.Json;
using Recipes.Client.Core.Models;

namespace Recipes.Client.Core.Services;

// DI: this constructor needs a file stream, which the container can't create by itself.
// That's why MauiProgram registers it with a factory function.
public class RatingsService : IRatingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly Task<Stream> _ratingsJsonStreamTask;
    private List<RatingDto>? _ratings;

    public RatingsService(Task<Stream> ratingsJsonStreamTask)
    {
        _ratingsJsonStreamTask = ratingsJsonStreamTask;
    }

    public async Task<IReadOnlyList<RatingDto>> LoadRatings(string recipeId)
    {
        _ratings ??= await ReadRatingsFile();
        return _ratings.Where(rating => rating.RecipeId == recipeId).ToList();
    }

    private async Task<List<RatingDto>> ReadRatingsFile()
    {
        await using var stream = await _ratingsJsonStreamTask;
        return await JsonSerializer.DeserializeAsync<List<RatingDto>>(stream, JsonOptions) ?? new();
    }
}
