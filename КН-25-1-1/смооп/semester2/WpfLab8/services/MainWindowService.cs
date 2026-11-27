using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;

namespace WpfLab8.services;

public class MainWindowService : NotifyBase
{
    private const string FilePath = "candidates.json";
    private readonly ObservableCollection<Candidate> _candidates = [];
    private Candidate? _selectedCandidate;
    private string _searchQuery = "";
    private string _selectedEducationFilter = "Усі";
    private string _selectedLanguageFilter = "Будь-яка";
    private int _minExperienceFilter;
    private bool _onlyWithComputerSkills;
    private bool _onlyWithRecommendations;
    private int _filteredCount;

    private static readonly Dictionary<string, Func<Candidate, bool>> LanguageRules = new()
    {
        ["Англійська (будь-який рівень)"] = c => c.EnglishLevel != Candidate.LangNone,
        ["Англійська (вільно)"] = c => c.EnglishLevel == Candidate.LangFluent,
        ["Німецька (будь-який рівень)"] = c => c.GermanLevel != Candidate.LangNone,
        ["Німецька (вільно)"] = c => c.GermanLevel == Candidate.LangFluent,
        ["Французька (будь-який рівень)"] = c => c.FrenchLevel != Candidate.LangNone,
        ["Французька (вільно)"] = c => c.FrenchLevel == Candidate.LangFluent,
    };

    public ICollectionView CandidatesView { get; }
    public string[] EducationFilterOptions { get; } = ["Усі", "Середня", "Середня спеціальна", "Вища"];
    public string[] LanguageFilterOptions { get; } = ["Будь-яка", .. LanguageRules.Keys];

    public Candidate? SelectedCandidate
    {
        get => _selectedCandidate;
        set => Set(ref _selectedCandidate, value);
    }

    public string SearchQuery { get => _searchQuery; set => SetFiltered(ref _searchQuery, value); }
    public string SelectedEducationFilter { get => _selectedEducationFilter; set => SetFiltered(ref _selectedEducationFilter, value); }
    public string SelectedLanguageFilter { get => _selectedLanguageFilter; set => SetFiltered(ref _selectedLanguageFilter, value); }
    public int MinExperienceFilter { get => _minExperienceFilter; set => SetFiltered(ref _minExperienceFilter, value); }
    public bool OnlyWithComputerSkills { get => _onlyWithComputerSkills; set => SetFiltered(ref _onlyWithComputerSkills, value); }
    public bool OnlyWithRecommendations { get => _onlyWithRecommendations; set => SetFiltered(ref _onlyWithRecommendations, value); }
    public string CandidatesCountText => $"Показано: {_filteredCount} з {_candidates.Count}";

    public MainWindowService()
    {
        CandidatesView = CollectionViewSource.GetDefaultView(_candidates);
        CandidatesView.Filter = MatchesFilters;
        LoadCandidates();
    }

    public void Add(Candidate candidate)
    {
        _candidates.Add(candidate);
        SelectedCandidate = candidate;
        SaveAndRefresh();
    }

    public void UpdateSelected(Candidate updated)
    {
        SelectedCandidate?.CopyFrom(updated);
        SaveAndRefresh();
    }

    public void DeleteSelected()
    {
        if (SelectedCandidate is null) return;
        _candidates.Remove(SelectedCandidate);
        SelectedCandidate = null;
        SaveAndRefresh();
    }

    public void ResetFilters()
    {
        _searchQuery = "";
        _selectedEducationFilter = "Усі";
        _selectedLanguageFilter = "Будь-яка";
        _minExperienceFilter = 0;
        _onlyWithComputerSkills = false;
        _onlyWithRecommendations = false;

        Raise(nameof(SearchQuery));
        Raise(nameof(SelectedEducationFilter));
        Raise(nameof(SelectedLanguageFilter));
        Raise(nameof(MinExperienceFilter));
        Raise(nameof(OnlyWithComputerSkills));
        Raise(nameof(OnlyWithRecommendations));
        Refresh();
    }

    public void LoadCandidates()
    {
        _candidates.Clear();
        foreach (var c in SaveCandidates.LoadFromFile(FilePath))
            _candidates.Add(c);
        Refresh();
    }

    private void SaveAndRefresh()
    {
        SaveCandidates.SaveToFile(FilePath, [.. _candidates]);
        Refresh();
    }

    private void SetFiltered<T>(ref T field, T value, string? propName = null)
    {
        if (Set(ref field, value, propName)) Refresh();
    }

    private void Refresh()
    {
        _filteredCount = 0;
        CandidatesView.Refresh();
        Raise(nameof(CandidatesCountText));
    }

    private bool MatchesFilters(object item)
    {
        if (item is not Candidate c) return false;
        string q = _searchQuery.Trim();

        bool ok = c.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)
            && (_selectedEducationFilter == "Усі" || c.Education == _selectedEducationFilter)
            && c.ExperienceYears >= _minExperienceFilter
            && (!_onlyWithComputerSkills || c.HasComputerSkills)
            && (!_onlyWithRecommendations || c.HasRecommendations)
            && (!LanguageRules.TryGetValue(_selectedLanguageFilter, out var rule) || rule(c));

        if (ok) _filteredCount++;
        return ok;
    }
}