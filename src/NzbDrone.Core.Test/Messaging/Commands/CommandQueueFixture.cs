using FizzWare.NBuilder;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Core.Messaging.Commands;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.Messaging.Commands
{
    [TestFixture]
    public class CommandQueueFixture : CoreTest<CommandQueue>
    {
        private void GivenStartedCommand(Command command)
        {
            var commandModel = Builder<CommandModel>
                .CreateNew()
                .With(c => c.Name = command.Name)
                .With(c => c.Body = command)
                .With(c => c.Status = CommandStatus.Started)
                .Build();

            Subject.Add(commandModel);
        }

        private void AddQueuedCommand(Command command)
        {
            var commandModel = Builder<CommandModel>
                .CreateNew()
                .With(c => c.Name = command.Name)
                .With(c => c.Body = command)
                .With(c => c.Status = CommandStatus.Queued)
                .Build();

            Subject.Add(commandModel);
        }

        [Test]
        public void should_not_return_another_type_exclusive_command_if_one_is_running()
        {
            GivenStartedCommand(new TypeExclusiveCommand());
            AddQueuedCommand(new TypeExclusiveCommand());

            Subject.TryGet(out var command);

            command.Should().BeNull();
        }

        [Test]
        public void should_return_regular_command_if_type_exclusive_command_is_running()
        {
            GivenStartedCommand(new TypeExclusiveCommand());
            AddQueuedCommand(new RegularCommand());

            Subject.TryGet(out var command);

            command.Should().NotBeNull();
            command.Status.Should().Be(CommandStatus.Started);
        }

        [Test]
        public void should_not_return_any_command_if_exclusive_command_is_running()
        {
            GivenStartedCommand(new ExclusiveCommand());
            AddQueuedCommand(new RegularCommand());

            Subject.TryGet(out var command);

            command.Should().BeNull();
        }

        [Test]
        public void should_not_return_exclusive_command_if_another_command_is_running()
        {
            GivenStartedCommand(new RegularCommand());
            AddQueuedCommand(new ExclusiveCommand());

            Subject.TryGet(out var command);

            command.Should().BeNull();
        }

        private class RegularCommand : Command
        {
        }

        private class TypeExclusiveCommand : Command
        {
            public override bool IsTypeExclusive => true;
        }

        private class ExclusiveCommand : Command
        {
            public override bool IsExclusive => true;
        }
    }
}
