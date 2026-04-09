using Connect.Core.Enums;

namespace Connect.Core.Models.Onboarding;

public class CompleteOnboardingRequest
{
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }

    /// <summary>User confirms they are 18+.</summary>
    public bool AgeVerified { get; set; }
}
