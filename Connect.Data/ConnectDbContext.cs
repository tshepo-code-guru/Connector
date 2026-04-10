using Connect.Core.Entities;
using Connect.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Connect.Data;

public class ConnectDbContext(DbContextOptions<ConnectDbContext> options) : DbContext(options)
{
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<UserPhoto> UserPhotos => Set<UserPhoto>();
    public DbSet<UserSocialLink> UserSocialLinks => Set<UserSocialLink>();
    public DbSet<TokenPackage> TokenPackages => Set<TokenPackage>();
    public DbSet<TokenWallet> TokenWallets => Set<TokenWallet>();
    public DbSet<TokenPurchase> TokenPurchases => Set<TokenPurchase>();
    public DbSet<TokenTransaction> TokenTransactions => Set<TokenTransaction>();
    public DbSet<PlatformEarningRule> PlatformEarningRules => Set<PlatformEarningRule>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<HostEarning> HostEarnings => Set<HostEarning>();
    public DbSet<HostBankAccount> HostBankAccounts => Set<HostBankAccount>();
    public DbSet<WithdrawalRequest> WithdrawalRequests => Set<WithdrawalRequest>();
    public DbSet<SessionRecording> SessionRecordings => Set<SessionRecording>();
    public DbSet<UserFollow> UserFollows => Set<UserFollow>();
    public DbSet<Tip> Tips => Set<Tip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConnectDbContext).Assembly);
    }
}
