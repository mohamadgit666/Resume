namespace Resume.Application.Contracts.DTOs;

public record SkillDto
(
    string Name,
    int? Level = null // Level می‌تواند 1 تا 5 باشد یا هر معیار دیگه
);
