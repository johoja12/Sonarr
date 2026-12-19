using System.Data.SQLite;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Common.EnvironmentInfo;
using NzbDrone.Core.Configuration;
using NzbDrone.Core.Datastore;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.Datastore
{
    [TestFixture]
    public class ConnectionStringFactoryFixture : CoreTest<ConnectionStringFactory>
    {
        [SetUp]
        public void Setup()
        {
            Mocker.GetMock<IConfigFileProvider>()
                  .SetupGet(v => v.PostgresHost)
                  .Returns((string)null);

            Mocker.GetMock<IAppFolderInfo>()
                  .SetupGet(v => v.AppDataFolder)
                  .Returns("/tmp/sonarr");
        }

        [Test]
        public void should_configure_sqlite_busy_timeout_for_five_seconds()
        {
            var connection = Subject.MainDbConnection.ConnectionString;
            var builder = new SQLiteConnectionStringBuilder(connection);

            builder.BusyTimeout.Should().Be(5000);
        }
    }
}
