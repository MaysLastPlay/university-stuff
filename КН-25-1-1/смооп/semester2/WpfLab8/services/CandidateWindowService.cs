using System;
using System.Collections.Generic;
using System.Linq;

namespace WpfLab8.services;

public class CandidateWindowService : NotifyBase
{
    private const int MinAge = 18;
    private const int MaxAge = 60;
    private const int MinWorkingAge = 16;

    private string _fullName = "";
    private DateTime? _birthDate = DateTime.Today.AddYears(-28);
    private string _education = "Вища";
    private int _experienceYears;
    private string _englishLevel = Candidate.LangNone;
    private string _germanLevel = Candidate.LangNone;
    private string _frenchLevel = Candidate.LangNone;
    private bool _hasComputerSkills = true;
    private bool _hasRecommendations;
    private string _validationError = "";

    public string WindowTitle { get; }
    public DateTime MinBirthDate => DateTime.Today.AddYears(-MaxAge);
    public DateTime MaxBirthDate => DateTime.Today.AddYears(-MinAge);

    public static IReadOnlyList<string> EducationOptions { get; } = ["Середня", "Середня спеціальна", "Вища"];
    public static IReadOnlyList<string> LanguageLevelOptions { get; } = [Candidate.LangNone, Candidate.LangDictionary, Candidate.LangFluent];

    public string FullName { get => _fullName; set => SetValidatable(ref _fullName, value); }
    public DateTime? BirthDate { get => _birthDate; set => SetValidatable(ref _birthDate, value); }
    public string Education { get => _education; set => SetValidatable(ref _education, value); }
    public int ExperienceYears { get => _experienceYears; set => SetValidatable(ref _experienceYears, value); }
    public string EnglishLevel { get => _englishLevel; set => Set(ref _englishLevel, value); }
    public string GermanLevel { get => _germanLevel; set => Set(ref _germanLevel, value); }
    public string FrenchLevel { get => _frenchLevel; set => Set(ref _frenchLevel, value); }
    public bool HasComputerSkills { get => _hasComputerSkills; set => Set(ref _hasComputerSkills, value); }
    public bool HasRecommendations { get => _hasRecommendations; set => Set(ref _hasRecommendations, value); }
    public string ValidationError { get => _validationError; private set => Set(ref _validationError, value); }

    public CandidateWindowService(Candidate? existing = null)
    {
        WindowTitle = existing is null ? "Додавання нового кандидата" : "Редагування кандидата";
        if (existing is null) return;

        _fullName = existing.FullName;
        _birthDate = existing.BirthDate;
        _education = existing.Education;
        _experienceYears = existing.ExperienceYears;
        _englishLevel = existing.EnglishLevel;
        _germanLevel = existing.GermanLevel;
        _frenchLevel = existing.FrenchLevel;
        _hasComputerSkills = existing.HasComputerSkills;
        _hasRecommendations = existing.HasRecommendations;
    }

    public Candidate? TryBuildCandidate()
    {
        ValidationError = Validate() ?? "";
        if (ValidationError.Length > 0) return null;

        var c = new Candidate();
        c.CopyFrom(new Candidate
        {
            FullName = FullName.Trim(),
            BirthDate = BirthDate,
            Education = Education,
            ExperienceYears = ExperienceYears,
            EnglishLevel = EnglishLevel,
            GermanLevel = GermanLevel,
            FrenchLevel = FrenchLevel,
            HasComputerSkills = HasComputerSkills,
            HasRecommendations = HasRecommendations
        });
        return c;
    }

    private void SetValidatable<T>(ref T field, T value, string? propName = null)
    {
        if (Set(ref field, value, propName))
            ValidationError = "";
    }

    private string? Validate()
    {
        string name = FullName.Trim();
        DateTime today = DateTime.Today;
        DateTime? dob = BirthDate?.Date;
        int? age = dob.HasValue ? GetAge(dob.Value, today) : null;

        if (name.Length == 0) return "Введіть П.І.П. кандидата.";
        if (name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length < 2)
            return "П.І.П. має містити щонайменше прізвище та ім'я.";
        if (name.Any(ch => !char.IsLetter(ch) && ch is not (' ' or '-' or '\'' or '’')))
            return "П.І.П. може містити лише літери, пробіли, дефіс або апостроф.";
        if (dob is null) return "Оберіть дату народження в календарі.";
        if (dob > today) return "Дата народження не може бути в майбутньому.";
        if (age is < MinAge or > MaxAge)
            return $"Вік кандидата для участі в конкурсі має становити від {MinAge} до {MaxAge} років.";
        if (ExperienceYears < 0 || ExperienceYears > age - MinWorkingAge)
            return $"Стаж роботи ({ExperienceYears} р.) не відповідає віку кандидата ({age} р.).";
        if (string.IsNullOrWhiteSpace(Education)) return "Оберіть рівень освіти.";

        return null;
    }

    private static int GetAge(DateTime dob, DateTime today)
    {
        int age = today.Year - dob.Year;
        return dob > today.AddYears(-age) ? age - 1 : age;
    }
}