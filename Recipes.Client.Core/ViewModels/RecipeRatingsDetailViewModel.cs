using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Recipes.Client.Core.Services;

namespace Recipes.Client.Core.ViewModels;

public class UserReviewViewModel
{
    public string ReviewerName { get; }
    public double Rating { get; }
    public string Review { get; }

    public UserReviewViewModel(string reviewerName, double rating, string review)
    {
        ReviewerName = reviewerName;
        Rating = rating;
        Review = review;
    }
}

// CollectionView grouping: a list with a Key
public class RatingGroup : List<UserReviewViewModel>
{
    public string Key { get; }

    public RatingGroup(string key, List<UserReviewViewModel> reviews) : base(reviews)
    {
        Key = key;
    }
}

public class RecipeRatingsDetailViewModel : ObservableObject
{
    // Chapter 8 passes the id of the recipe; until then always recipe-1.
    private const string DemoRecipeId = "recipe-1";

    private readonly IRatingsService _ratingsService;

    // CollectionView grouping: list of groups
    private List<RatingGroup> _groupedReviews = new();
    public List<RatingGroup> GroupedReviews
    {
        get => _groupedReviews;
        private set => SetProperty(ref _groupedReviews, value);
    }

    // CollectionView multiple selection: SelectedItems
    public ObservableCollection<object> SelectedReviews { get; } = new();

    public IRelayCommand ReportReviewsCommand { get; }

    private string _reportMessage = "Select reviews to report them.";
    public string ReportMessage
    {
        get => _reportMessage;
        private set => SetProperty(ref _reportMessage, value);
    }

    // DI: the ratings service is injected by the container
    public RecipeRatingsDetailViewModel(IRatingsService ratingsService)
    {
        _ratingsService = ratingsService;

        // CanExecute: only enabled while something is selected
        ReportReviewsCommand = new RelayCommand(ReportReviews, () => SelectedReviews.Any());

        // ObservableCollection: CollectionChanged re-checks CanExecute
        SelectedReviews.CollectionChanged += SelectedReviews_CollectionChanged;

        _ = LoadData(DemoRecipeId);
    }

    // Loaded async: the page is already visible when GroupedReviews is set,
    // so GroupedReviews must raise PropertyChanged (it does, via SetProperty).
    private async Task LoadData(string recipeId)
    {
        var ratings = await _ratingsService.LoadRatings(recipeId);

        // CollectionView grouping: group the reviews by rating
        GroupedReviews = ratings
            .Select(r => new UserReviewViewModel(r.ReviewerName, r.Rating, r.Review))
            .GroupBy(r => Math.Round(r.Rating / .5) * .5)
            .OrderByDescending(g => g.Key)
            .Select(g => new RatingGroup(g.Key.ToString(), g.ToList()))
            .ToList();
    }

    private void SelectedReviews_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => ReportReviewsCommand.NotifyCanExecuteChanged();

    private void ReportReviews()
    {
        var selected = SelectedReviews.Cast<UserReviewViewModel>().ToList();

        ReportMessage = $"Reported: {string.Join(", ", selected.Select(r => r.ReviewerName))}";

        SelectedReviews.Clear();
    }
}
