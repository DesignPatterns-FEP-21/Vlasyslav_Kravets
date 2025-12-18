using MongoDB.Driver;
using SmartPlanner.Api.Data;
using SmartPlanner.Api.Domain.Models;

namespace SmartPlanner.Api.Services.Planner;

public class PlanMongoRepository : IPlanRepository
{
    private readonly IMongoCollection<Plan> _plans;
    private readonly IMongoCollection<UserPreference> _prefs;
    private readonly IMongoCollection<WeatherRecord> _weather;

    public PlanMongoRepository(MongoDbContext ctx)
    {
        _plans = ctx.Database.GetCollection<Plan>("plans");
        _prefs = ctx.Database.GetCollection<UserPreference>("preferences");
        _weather = ctx.Database.GetCollection<WeatherRecord>("weather");
    }

    public async Task<Plan?> GetLatestPlanAsync(string userId)
    {
        return await _plans.Find(p => p.UserId == userId)
            .SortByDescending(p => p.Date)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Plan>> GetPlansAsync(string userId)
    {
        return await _plans.Find(p => p.UserId == userId).ToListAsync();
    }

    public async Task<UserPreference?> GetPreferenceAsync(string userId)
    {
        return await _prefs.Find(p => p.UserId == userId).FirstOrDefaultAsync();
    }

    public async Task<List<UserPreference>> GetAllPreferencesAsync()
    {
        return await _prefs.Find(_ => true).ToListAsync();
    }

    public async Task UpsertPreferenceAsync(UserPreference pref)
    {
        var filter = Builders<UserPreference>.Filter.Eq(p => p.UserId, pref.UserId);
        await _prefs.ReplaceOneAsync(filter, pref, new ReplaceOptions { IsUpsert = true });
    }

    public async Task SavePlanAsync(Plan plan)
    {
        var existing = await _plans.Find(p => p.UserId == plan.UserId && p.Date == plan.Date).FirstOrDefaultAsync();
        if (existing != null)
        {
            await _plans.DeleteOneAsync(p => p.Id == existing.Id);
        }

        if (plan.WeatherRecord != null)
        {
            var wr = plan.WeatherRecord;
            var found = await _weather.Find(w => w.Date == wr.Date && w.Location == wr.Location && w.Condition == wr.Condition && w.Temperature == wr.Temperature).FirstOrDefaultAsync();
            if (found == null)
            {
                await _weather.InsertOneAsync(wr);
                plan.WeatherRecordId = wr.Id;
            }
            else
            {
                plan.WeatherRecordId = found.Id;
                plan.WeatherRecord = found;
            }
        }

        await _plans.InsertOneAsync(plan);
    }
}
