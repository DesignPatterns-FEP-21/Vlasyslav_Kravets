using SmartPlanner.Api.Domain.Models;

namespace SmartPlanner.Api.Services.Planner;

public interface IPlanRepository
{
    Task<Plan?> GetLatestPlanAsync(string userId);
    Task<List<Plan>> GetPlansAsync(string userId);
    Task<UserPreference?> GetPreferenceAsync(string userId);
    Task<List<UserPreference>> GetAllPreferencesAsync();
    Task UpsertPreferenceAsync(UserPreference pref);
    Task SavePlanAsync(Plan plan);
}
