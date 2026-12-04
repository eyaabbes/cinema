//cette classe permet de recupere les parametres depuis appsettings.json
public class MongoDbSettings
{
    public string ConnectionString { get; set; } = null!;

    public string DatabaseName { get; set; } = null!;
}