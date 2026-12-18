namespace Portfolio.Models;

/// <summary>Todo o conteúdo do site, carregado de wwwroot/data/portfolio.json.</summary>
public sealed record PortfolioContent(
    Profile Profile,
    IReadOnlyList<Project> Projects,
    IReadOnlyList<Experience> Experiences,
    IReadOnlyList<SkillGroup> SkillGroups,
    IReadOnlyList<Education> Education,
    IReadOnlyList<Certification> Certifications,
    IReadOnlyList<string> Courses,
    IReadOnlyList<Language> Languages);

public sealed record Profile(
    string Name,
    string Role,
    string Headline,
    string Summary,
    string Location,
    string Availability,
    string Email,
    string LinkedIn,
    string GitHub,
    string ResumeUrl,
    string PhotoUrl,
    IReadOnlyList<Metric> Highlights);

public sealed record Metric(string Value, string Label);

public sealed record Link(string Label, string Url);

public sealed record Project(
    string Title,
    string Category,
    string Summary,
    IReadOnlyList<string> Details,
    IReadOnlyList<string> Stack,
    IReadOnlyList<Metric> Metrics,
    IReadOnlyList<Link> Links,
    bool Featured = false,
    bool Live = false);

public sealed record Experience(
    string Role,
    string Company,
    string Period,
    string Location,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Stack);

public sealed record SkillGroup(string Name, IReadOnlyList<string> Skills);

public sealed record Education(string Degree, string Institution, string Period);

public sealed record Certification(string Name, string Issuer, string Date);

public sealed record Language(string Name, string Level);
