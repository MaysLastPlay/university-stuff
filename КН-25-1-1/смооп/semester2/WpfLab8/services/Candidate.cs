using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfLab8.services;

public class Candidate : INotifyPropertyChanged
{
    public const string LangNone = "Не володію";
    public const string LangDictionary = "Читаю та перекладаю зі словником";
    public const string LangFluent = "Володію вільно";

    private string _fullName = string.Empty;
    private DateTime? _birthDate = DateTime.Today.AddYears(-28);
    private string _education = "Вища";
    private int _experienceYears;
    private string _englishLevel = LangNone;
    private string _germanLevel = LangNone;
    private string _frenchLevel = LangNone;
    private bool _hasComputerSkills = true;
    private bool _hasRecommendations;

    public string FullName { get => _fullName; set => Set(ref _fullName, value); }
    public DateTime? BirthDate { get => _birthDate; set => Set(ref _birthDate, value); }
    public string Education { get => _education; set => Set(ref _education, value); }
    public int ExperienceYears { get => _experienceYears; set => Set(ref _experienceYears, value); }
    public string EnglishLevel { get => _englishLevel; set => Set(ref _englishLevel, value, nameof(LanguagesSummary)); }
    public string GermanLevel { get => _germanLevel; set => Set(ref _germanLevel, value, nameof(LanguagesSummary)); }
    public string FrenchLevel { get => _frenchLevel; set => Set(ref _frenchLevel, value, nameof(LanguagesSummary)); }
    public bool HasComputerSkills { get => _hasComputerSkills; set => Set(ref _hasComputerSkills, value, nameof(AdditionalInfoSummary)); }
    public bool HasRecommendations { get => _hasRecommendations; set => Set(ref _hasRecommendations, value, nameof(AdditionalInfoSummary)); }

    public string LanguagesSummary
    {
        get
        {
            var parts = new List<string>(3);
            if (_englishLevel != LangNone) parts.Add($"Англійська ({_englishLevel.ToLower()})");
            if (_germanLevel != LangNone) parts.Add($"Німецька ({_germanLevel.ToLower()})");
            if (_frenchLevel != LangNone) parts.Add($"Французька ({_frenchLevel.ToLower()})");

            return parts.Count == 0
                ? "Іноземні мови: не володіє"
                : $"Мови: {string.Join("; ", parts)}";
        }
    }

    public string AdditionalInfoSummary
    {
        get
        {
            string pcText = _hasComputerSkills ? "Володіє ПК" : "Без навичок ПК";
            string recText = _hasRecommendations ? "Є рекомендації" : "Без рекомендацій";
            return $"{pcText}  •  {recText}";
        }
    }

    public void CopyFrom(Candidate source)
    {
        FullName = source.FullName;
        BirthDate = source.BirthDate;
        Education = source.Education;
        ExperienceYears = source.ExperienceYears;
        EnglishLevel = source.EnglishLevel;
        GermanLevel = source.GermanLevel;
        FrenchLevel = source.FrenchLevel;
        HasComputerSkills = source.HasComputerSkills;
        HasRecommendations = source.HasRecommendations;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, string? extraNotify = null, [CallerMemberName] string? propName = null)
    {
        if (Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        if (extraNotify is not null)
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(extraNotify));
    }
}