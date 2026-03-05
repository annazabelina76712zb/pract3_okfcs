using CinemaTicketSystem;

namespace CinemaTicketSystem_Tests
{
    public class CinemaTicketSystem_Test
    {
        //обычный билет
        [Fact]
        public void Regular_ticket()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 27;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = TimeSpan.FromHours(14);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(300, otv);
        }
        //бесплатный билет для детей до 6 лет
        [Fact]
        public void Children_free_ticket()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 4;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = TimeSpan.FromHours(14);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(0, otv);
        }
        //скидка на билет для детей от 6 до 17 лет (неверный расчёт, составлен баг репорт)
        [Fact]
        public void Children_ticket()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 16;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = TimeSpan.FromHours(14);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(180, otv);
        }
        //скидка на билет для студентов
        [Fact]
        public void Student_ticket()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 18;
            calc.IsStudent = true;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = TimeSpan.FromHours(14);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(240, otv);
        }
        //проверка, что скидка не рассчитывается для студента вне диапозона 18-25
        [Fact]
        public void Student_ticket_age()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 26;
            calc.IsStudent = true;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = TimeSpan.FromHours(14);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(300, otv);
        }
        //скидка по средам
        [Fact]
        public void ticket_Wednesday()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 27;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Wednesday;
            calc.SessionTime = TimeSpan.FromHours(14);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(210, otv);
        }
        //скидка утрення до 12:00
        [Fact]
        public void ticket_Morning()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 27;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 08, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(255, otv);
        }
        //скидка пенсионерам (ошибочный расчёт, составлен багрепорт)
        [Fact]
        public void ticket_Pensioner()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 66;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(150, otv);
        }
        //наценка обычного билета с вип местом
        [Fact]
        public void ticket_Vip()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 27;
            calc.IsStudent = false;
            calc.IsVip = true;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(600, otv);
        }
        //вип билет + скидка утренняя
        [Fact]
        public void ticket_Vip_Mor()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 27;
            calc.IsStudent = false;
            calc.IsVip = true;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 10, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(510, otv);
        }
        //вип билет + скидка по средам
        [Fact]
        public void ticket_Vip_Wed()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 27;
            calc.IsStudent = false;
            calc.IsVip = true;
            calc.Day = DayOfWeek.Wednesday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(420, otv);
        }
        //вип билет + скидка студента
        [Fact]
        public void ticket_Vip_Student()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 19;
            calc.IsStudent = true;
            calc.IsVip = true;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(480, otv);
        }
        //вип билет + скидка пенсионерам (неверный расчёт, составлен багрепорт)
        [Fact]
        public void ticket_Vip_Pensioner()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 66;
            calc.IsStudent = false;
            calc.IsVip = true;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(300, otv);
        }
        //вип билет + скидка утренняя + скидка в среду (неверный расчёт, составлен баг репорт)
        [Fact]
        public void ticket_Vip_Morn_Wed()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 20;
            calc.IsStudent = false;
            calc.IsVip = true;
            calc.Day = DayOfWeek.Wednesday;
            calc.SessionTime = new TimeSpan(0, 09, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(330, otv);
        }
   
        [Fact]
        public void ticket_Vip_children()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 7;
            calc.IsStudent = false;
            calc.IsVip = true;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(420, otv);
        }

        //проверка на максимальный неверный возраст
        [Fact]
        public void Incorrect_ageMax()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 121;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            Assert.Throws<ArgumentOutOfRangeException>(() => sys.CalculatePrice(calc));

        }
        //проверка на минимальный неверный возраст
        [Fact]
        public void Incorrect_ageMin()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = -1;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Monday;
            calc.SessionTime = new TimeSpan(0, 14, 0, 0);

            var sys = new TicketPriceCalculator();
            Assert.Throws<ArgumentOutOfRangeException>(() => sys.CalculatePrice(calc));

        }

        //скидка на обычный билет утренняя+в среду (неверный расчёт, составлен багрепорт)
        [Fact]
        public void ticket_Wednesday_Morning()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 27;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Wednesday;
            calc.SessionTime = new TimeSpan(0, 08, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(165, otv);
        }
        //проверка на максимальную скидку (неверный расчёт, составлен багрепорт)
        [Fact]
        public void ticket_discountMax()
        {
            TicketRequest? calc = new TicketRequest();
            calc.Age = 70;
            calc.IsStudent = false;
            calc.IsVip = false;
            calc.Day = DayOfWeek.Wednesday;
            calc.SessionTime = new TimeSpan(0, 08, 0, 0);

            var sys = new TicketPriceCalculator();
            var otv = sys.CalculatePrice(calc);
            Assert.Equal(15, otv);
        }
    }
}