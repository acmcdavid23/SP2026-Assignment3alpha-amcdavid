using SP2026_Assignment3_amcdavid.Models;
using System.Collections.Generic;

namespace SP2026_Assignment3_amcdavid.ViewModels
{
    public class ActorDetailsViewModel
    {
        public Actor Actor { get; set; }

        // Reddit comments and sentiment
        public List<(string Comment, string Sentiment)> RedditSentiments { get; set; } = new();

        // Overall sentiment for the actor
        public string OverallSentiment { get; set; } = string.Empty;

        // Movies the actor is in (for display in Details page)
        public List<Movie> Movies { get; set; } = new();
    }
}