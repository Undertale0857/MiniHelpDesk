
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;

namespace MiniHelpDeskTests
{
    [TestClass]
    public class TicketTests
    {
        [TestMethod]
        public void AddTicket_ShouldAddTicketAndAssignId()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Problem z logowaniem",
                Description = "Nie mogę zalogować się do aplikacji",
                Priority = "Wysoki"
            };

            repository.Add(ticket);

            Assert.AreEqual(1, repository.GetAll().Count);
            Assert.IsTrue(ticket.Id > 0);
        }

        [TestMethod]
        public void GetById_ShouldReturnCorrectTicket()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Problem z aplikacją",
                Description = "Aplikacja działa nieprawidłowo"
            };

            repository.Add(ticket);

            var result = repository.GetById(ticket.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(ticket.Id, result.Id);
        }

        [TestMethod]
        public void Delete_ShouldRemoveTicket()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Zgłoszenie do usunięcia",
                Description = "Opis zgłoszenia"
            };

            repository.Add(ticket);
            repository.Delete(ticket.Id);

            Assert.AreEqual(0, repository.GetAll().Count);
        }

        [TestMethod]
        public void Validate_ShouldRejectEmptyTitle()
        {
            var ticket = new Ticket
            {
                Title = "",
                Description = "Poprawny opis zgłoszenia",
                Priority = "Średni"
            };

            var result = TicketValidator.Validate(ticket);

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Validate_ShouldAcceptCorrectTicket()
        {
            var ticket = new Ticket
            {
                Title = "Problem z logowaniem",
                Description = "Nie mogę zalogować się do aplikacji",
                Priority = "Średni"
            };

            var result = TicketValidator.Validate(ticket);

            Assert.IsNull(result);
        }
    }
}
