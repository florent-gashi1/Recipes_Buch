namespace Recipes.Client.Core.Models;

// One rating as it is stored in ratings.json.
public record RatingDto(string RecipeId, string ReviewerName, double Rating, string Review);
