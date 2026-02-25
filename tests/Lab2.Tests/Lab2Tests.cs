using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Proxies;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;
using Itmo.ObjectOrientedProgramming.Lab2.Topics;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class Lab2Tests
{
    [Fact]
    public void FirstTestcase_ReceiveUnreadMessage()
    {
        var user = new User("Marina");
        var msg = new Message("Header", "Body", ImportanceLevel.Low);

        user.Receive(msg);

        Assert.Single(user.Inbox);
        Assert.Equal(MessageStatus.Unread, user.Inbox.First().Status);
    }

    [Fact]
    public void SecondTestcase_ChangeReadStatus()
    {
        var user = new User("Abella");
        var msg = new Message("Header", "Body?", ImportanceLevel.Low);

        user.Receive(msg);

        user.MarkMessageAsRead(msg);

        Assert.Equal(MessageStatus.Read, user.Inbox.First().Status);
    }

    [Fact]
    public void ThirdTestcase_ChangeReadStatusSecondTime()
    {
        var user = new User("Levi");
        var msg = new Message("Header", "Body", ImportanceLevel.Low);

        user.Receive(msg);

        user.MarkMessageAsRead(msg);

        Assert.Throws<InvalidOperationException>(() => user.MarkMessageAsRead(msg));
    }

    [Fact]
    public void FourthTestcase_MessageBelowImportanceLevel()
    {
        var mockOutput = new MockOutput();
        var user = new User("Daan");
        var recipient = new UserRecipient(user, mockOutput);

        var filter = new FilterProxy(recipient, ImportanceLevel.Medium, mockOutput);
        var msg = new Message("Header", "Body", ImportanceLevel.Low);

        filter.Receive(msg);

        Assert.Empty(user.Inbox);
        Assert.Contains("[FILTER]", string.Join(string.Empty, mockOutput.Logs), StringComparison.InvariantCultureIgnoreCase);
    }

    [Fact]
    public void FifthTestcase_LogRecipientReceivesMessage()
    {
        var mockOutput = new MockOutput();
        var user = new User("O'saa");
        var recipient = new UserRecipient(user, mockOutput);

        var logger = new LoggingProxy(recipient, mockOutput);
        var msg = new Message("Header", "Body", ImportanceLevel.Medium);

        logger.Receive(msg);

        Assert.Single(user.Inbox);
        Assert.Contains("[LOG]", string.Join(string.Empty, mockOutput.Logs), StringComparison.InvariantCultureIgnoreCase);
    }

    [Fact]
    public void SixthTestcase_FormatterAndFileWriter()
    {
        var mockFormatter = new MockFormatter();
        var mockWriter = new MockFileWriter();
        var archiver = new FormattingArchiver(mockFormatter, "test.md", mockWriter);

        var msg = new Message("Header", "Body", ImportanceLevel.High);

        archiver.Archive(msg);

        Assert.True(mockFormatter.Called);
        Assert.True(mockWriter.Called);
        Assert.Contains("# Header", mockWriter.LastContent, StringComparison.Ordinal);
    }

    [Fact]
    public void SeventhTestcase_MultiRecipient()
    {
        var mockOutput = new MockOutput();
        var user = new User("Marcoh");

        var normalRecipient = new UserRecipient(user, mockOutput);
        var filteredRecipient = new FilterProxy(new UserRecipient(user, mockOutput), ImportanceLevel.Medium, mockOutput);

        var group = new GroupRecipient("Admins", mockOutput);
        group.AddRecipient(normalRecipient);
        group.AddRecipient(filteredRecipient);

        var topic = new Topic("Notifications", mockOutput);
        topic.Subscribe(group);

        var msg = new Message("Header", "Body", ImportanceLevel.Low);
        topic.Send(msg);

        Assert.Single(user.Inbox);
        Assert.Contains("[TOPIC: ", string.Join(string.Empty, mockOutput.Logs), StringComparison.InvariantCulture);
        Assert.Contains("[GROUP: ", string.Join(string.Empty, mockOutput.Logs), StringComparison.InvariantCulture);
    }
}