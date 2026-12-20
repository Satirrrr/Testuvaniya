using System;
using System.Linq;
using AnalaizerClassLibrary;
using ErrorLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalcClassBr.Tests
{
    /// <summary>
    /// Перевірки пункту 4.3 «Додаткові вимоги до вхідного виразу».
    /// Кожен регіон відповідає підпункту 4.3.1 – 4.3.7.
    /// Тести працюють через AnalaizerClass.Estimate() (повний цикл: дужки → унарні → формат → ОПЗ → обчислення).
    /// </summary>
    [TestClass]
    public class AnalyzerRequirementsTests
    {
        // ------------------------------------------------------------------
        // Допоміжні методи
        // ------------------------------------------------------------------

        /// <summary>Запускає аналізатор на виразі (стан у класі статичний).</summary>
        private static string Calc(string expr)
        {
            AnalaizerClass.ShowMessage = false;      // щоб не з'являлись MessageBox-и
            AnalaizerClass.expression = expr;
            return AnalaizerClass.Estimate();
        }

        /// <summary>Повідомлення про помилку у форматі, який повертає аналізатор (з префіксом '&amp;').</summary>
        private static string Err(string message) => "&" + message;

        /// <summary>Те саме, але з підстановкою позиції символу замість &lt;i&gt;.</summary>
        private static string ErrAt(string message, int position) =>
            "&" + ErrorsExpression.GetFullStringError(message, position);

        /// <summary>"1+1+1+..." — рівно <paramref name="numbers"/> чисел і numbers-1 операторів.</summary>
        private static string OnesChain(int numbers) =>
            string.Join("+", Enumerable.Repeat("1", numbers));

        /// <summary>Вираз "1+000…01" заданої довжини (довжина рахується в символах без пропусків).</summary>
        private static string ExpressionOfLength(int length)
        {
            // "1+" (2 символи) + нулі + "1" (1 символ)
            return "1+" + new string('0', length - 3) + "1";
        }

        // ==================================================================
        // 4.3.1  Максимальне сумарне число операторів і чисел – 30
        // ==================================================================
        #region 4.3.1

        [TestMethod]
        public void Count_29Items_IsAccepted()
        {
            // 15 чисел + 14 операторів = 29
            string expr = OnesChain(15);
            Assert.AreEqual("15", Calc(expr));
        }

        [TestMethod]
        public void Count_Exactly30Items_IsAccepted()
        {
            // унарний мінус + 15 чисел + 14 бінарних операторів = 30
            string expr = "-" + OnesChain(15);         // -1+1+...+1  (14 одиниць додається до -1)
            Assert.AreEqual("13", Calc(expr));
        }

        [TestMethod]
        public void Count_31Items_ReturnsError08()
        {
            // 16 чисел + 15 операторів = 31
            string expr = OnesChain(16);
            Assert.AreEqual(Err(ErrorsExpression.ERROR_08), Calc(expr));
        }

        [TestMethod]
        public void Count_UnaryOperatorsAreCounted_ReturnsError08()
        {
            // 15 чисел + 14 бінарних + 2 унарні мінуси = 31
            string expr = "-1+-1" + string.Concat(Enumerable.Repeat("+1", 13));
            Assert.AreEqual(Err(ErrorsExpression.ERROR_08), Calc(expr));
        }

        [TestMethod]
        public void Count_WayOverLimit_ReturnsError08()
        {
            string expr = OnesChain(100);
            Assert.AreEqual(Err(ErrorsExpression.ERROR_08), Calc(expr));
        }

        #endregion

        // ==================================================================
        // 4.3.2  Максимальна глибина вкладеності структури в дужках – 3
        // ==================================================================
        #region 4.3.2

        [TestMethod]
        [DataRow("(1+2)", "3", DisplayName = "Глибина 1")]
        [DataRow("((1+2)*3)", "9", DisplayName = "Глибина 2")]
        [DataRow("(((1+2)*3)-4)", "5", DisplayName = "Глибина 3 (межа)")]
        [DataRow("(1+(2+(3+4)))", "10", DisplayName = "Глибина 3, вкладення в кінці")]
        [DataRow("(((1)))", "1", DisplayName = "Глибина 3, лише число")]
        [DataRow("(1+2)+(3+4)+(5+6)+(7+8)", "36", DisplayName = "Послідовні дужки (глибина 1)")]
        [DataRow("((1+2)*(3+4))+5", "26", DisplayName = "Дві групи глибини 2")]
        public void BracketDepth_UpTo3_IsAccepted(string expr, string expected)
        {
            Assert.AreEqual(expected, Calc(expr));
        }

        [TestMethod]
        [DataRow("((((1))))", 3, DisplayName = "Глибина 4: ((((1))))")]
        [DataRow("((((1+2)*3)-4)/5)", 3, DisplayName = "Глибина 4 на початку виразу")]
        [DataRow("(1+(2+(3+(4+5))))", 9, DisplayName = "Глибина 4 в кінці виразу")]
        [DataRow("5+(1+(2+(3+(4+5))))", 11, DisplayName = "Глибина 4 після оператора")]
        public void BracketDepth_4_ReturnsError01_AtFourthOpenBracket(string expr, int expectedPosition)
        {
            // Позиція помилки — індекс четвертої відкриваючої дужки
            Assert.AreEqual(ErrAt(ErrorsExpression.ERROR_01, expectedPosition), Calc(expr));
        }

        [TestMethod]
        public void BracketDepth_Deeper_ReturnsError01()
        {
            string result = Calc("(((((1)))))");
            Assert.AreEqual(ErrAt(ErrorsExpression.ERROR_01, 3), result);
        }

        #endregion

        // ==================================================================
        // 4.3.3  Унарний мінус — «m», унарний плюс — «p»
        // ==================================================================
        #region 4.3.3

        [TestMethod]
        [DataRow("-5", "m5", DisplayName = "'-' на початку → m")]
        [DataRow("+5", "p5", DisplayName = "'+' на початку → p")]
        [DataRow("5-3", "5-3", DisplayName = "Бінарний мінус не змінюється")]
        [DataRow("5+3", "5+3", DisplayName = "Бінарний плюс не змінюється")]
        [DataRow("(-5)", "(m5)", DisplayName = "'-' після '(' → m")]
        [DataRow("(+5)", "(p5)", DisplayName = "'+' після '(' → p")]
        [DataRow("5*-3", "5*m3", DisplayName = "'-' після оператора → m")]
        [DataRow("2*+3", "2*p3", DisplayName = "'+' після оператора → p")]
        [DataRow("-(2)", "m(2)", DisplayName = "'-' перед дужкою → m")]
        [DataRow("+(2)", "p(2)", DisplayName = "'+' перед дужкою → p")]
        public void UnaryOperators_AreReplacedBySymbols_M_And_P(string input, string expected)
        {
            Assert.AreEqual(expected, AnalaizerClass.ReplaceUnaryPlusMinus(input));
        }

        [TestMethod]
        [DataRow("m5", "-5", DisplayName = "m5 = -5")]
        [DataRow("p5", "5", DisplayName = "p5 = 5")]
        [DataRow("-5", "-5", DisplayName = "-5 = -5")]
        [DataRow("+5", "5", DisplayName = "+5 = 5")]
        [DataRow("5+m3", "2", DisplayName = "5 + m3")]
        [DataRow("5+p3", "8", DisplayName = "5 + p3")]
        [DataRow("5-m3", "8", DisplayName = "5 - m3")]
        [DataRow("5--3", "8", DisplayName = "5 - (-3) без дужок")]
        [DataRow("5+-3", "2", DisplayName = "5 + (-3) без дужок")]
        [DataRow("5*-3", "-15", DisplayName = "5 * (-3) без дужок")]
        [DataRow("2*(-3)", "-6", DisplayName = "2 * (-3)")]
        [DataRow("m(2+3)", "-5", DisplayName = "m(2+3)")]
        [DataRow("-(2+3)", "-5", DisplayName = "-(2+3)")]
        [DataRow("p(2+3)", "5", DisplayName = "p(2+3)")]
        [DataRow("(m5)", "-5", DisplayName = "(m5)")]
        [DataRow("m2*m3", "6", DisplayName = "m2 * m3")]
        [DataRow("m5+p5", "0", DisplayName = "m5 + p5")]
        [DataRow("m(m2+p3)", "-1", DisplayName = "m(m2 + p3)")]
        public void UnaryOperators_AreEvaluatedCorrectly(string expr, string expected)
        {
            Assert.AreEqual(expected, Calc(expr));
        }

        [TestMethod]
        public void UnaryOperator_AfterNumber_ReturnsError01()
        {
            // «2m3» — унарний оператор не може стояти одразу після числа
            Assert.AreEqual(ErrAt(ErrorsExpression.ERROR_01, 1), Calc("2m3"));
        }

        [TestMethod]
        public void UnaryOperator_WithoutOperand_ReturnsError05()
        {
            // «5+m» — після унарного оператора немає операнда
            Assert.AreEqual(Err(ErrorsExpression.ERROR_05), Calc("5+m"));
        }

        #endregion

        // ==================================================================
        // 4.3.4  Частка — «/», залишок — «mod»
        // ==================================================================
        #region 4.3.4

        [TestMethod]
        [DataRow("8/2", "4", DisplayName = "8 / 2")]
        [DataRow("7/2", "3", DisplayName = "7 / 2 = 3 (цілочисельне ділення)")]
        [DataRow("0/5", "0", DisplayName = "0 / 5")]
        [DataRow("m7/2", "-3", DisplayName = "-7 / 2 = -3")]
        [DataRow("6/3/2", "1", DisplayName = "6 / 3 / 2 (зліва направо)")]
        [DataRow("(8+4)/(1+2)", "4", DisplayName = "(8+4) / (1+2)")]
        public void Division_Slash_ReturnsQuotient(string expr, string expected)
        {
            Assert.AreEqual(expected, Calc(expr));
        }

        [TestMethod]
        [DataRow("5/0", DisplayName = "5 / 0")]
        [DataRow("0/0", DisplayName = "0 / 0")]
        [DataRow("5/(2-2)", DisplayName = "5 / (2-2)")]
        public void Division_ByZero_ReturnsError09(string expr)
        {
            Assert.AreEqual(Err(ErrorsExpression.ERROR_09), Calc(expr));
        }

        // У програмі оператор залишку позначається символом '%' (кнопка «Mod» вставляє саме його).
        [TestMethod]
        [DataRow("7%3", "1", DisplayName = "7 mod 3 = 1")]
        [DataRow("8%2", "0", DisplayName = "8 mod 2 = 0")]
        [DataRow("2%5", "2", DisplayName = "2 mod 5 = 2")]
        [DataRow("m7%3", "-1", DisplayName = "-7 mod 3 = -1")]
        [DataRow("7%m3", "1", DisplayName = "7 mod -3 = 1")]
        [DataRow("10%(2+1)", "1", DisplayName = "10 mod (2+1) = 1")]
        public void Modulo_Percent_ReturnsRemainder(string expr, string expected)
        {
            Assert.AreEqual(expected, Calc(expr));
        }

        [TestMethod]
        public void Modulo_ByZero_ReturnsError09()
        {
            Assert.AreEqual(Err(ErrorsExpression.ERROR_09), Calc("5%0"));
        }

        // За вимогою 4.3.4 залишок записується словом «mod». Зараз аналізатор такого запису не розуміє:
        // 'm' трактується як унарний мінус, а 'o' / 'd' — як невідомі символи (Error 02).
        [TestMethod]
        [DataRow("7mod3", "1", DisplayName = "7mod3")]
        [DataRow("10 mod 4", "2", DisplayName = "10 mod 4")]
        [DataRow("(7+1) mod 3", "2", DisplayName = "(7+1) mod 3")]
        public void Modulo_WordMod_ReturnsRemainder_PerSpec(string expr, string expected)
        {
            Assert.AreEqual(expected, Calc(expr));
        }

        #endregion

        // ==================================================================
        // 4.3.5  Між операторами, дужками і числами — будь-яка кількість пропусків
        // ==================================================================
        #region 4.3.5

        [TestMethod]
        [DataRow("1+2", "3", DisplayName = "Без пропусків")]
        [DataRow(" 1 + 2 ", "3", DisplayName = "По одному пропуску")]
        [DataRow("1    +    2", "3", DisplayName = "Кілька пропусків між елементами")]
        [DataRow("   1   +   2   ", "3", DisplayName = "Пропуски на початку і в кінці")]
        [DataRow("( 1 + 2 ) * 3", "9", DisplayName = "Пропуски біля дужок")]
        [DataRow("(  (1 + 2)  *  3 )", "9", DisplayName = "Пропуски між вкладеними дужками")]
        [DataRow("1 +  ( 2 * 3 )", "7", DisplayName = "Різна кількість пропусків")]
        [DataRow("- 5", "-5", DisplayName = "Пропуск після унарного мінуса")]
        [DataRow("5 + - 3", "2", DisplayName = "Пропуски навколо унарного мінуса")]
        [DataRow("5 + m 3", "2", DisplayName = "Пропуски навколо 'm'")]
        [DataRow("8 / 2", "4", DisplayName = "Пропуски навколо '/'")]
        [DataRow("7 % 3", "1", DisplayName = "Пропуски навколо '%'")]
        public void Spaces_BetweenOperatorsBracketsAndNumbers_AreIgnored(string expr, string expected)
        {
            Assert.AreEqual(expected, Calc(expr));
        }

        [TestMethod]
        public void Spaces_Many_AreIgnored()
        {
            string manySpaces = new string(' ', 1000);
            string expr = manySpaces + "(" + manySpaces + "1" + manySpaces + "+" + manySpaces + "2" + manySpaces + ")" +
                          manySpaces + "*" + manySpaces + "3" + manySpaces;
            Assert.AreEqual("9", Calc(expr));
        }

        #endregion

        // ==================================================================
        // 4.3.6  Дозволяється використовувати лише дужки виду «(» і «)»
        // ==================================================================
        #region 4.3.6

        [TestMethod]
        [DataRow("[1+2]", 0, DisplayName = "Квадратні дужки [1+2]")]
        [DataRow("{1+2}", 0, DisplayName = "Фігурні дужки {1+2}")]
        [DataRow("<1+2>", 0, DisplayName = "Кутові дужки <1+2>")]
        [DataRow("2*[3+4]", 2, DisplayName = "Квадратні дужки всередині виразу")]
        [DataRow("2*{3+4}", 2, DisplayName = "Фігурні дужки всередині виразу")]
        [DataRow("1+2]", 3, DisplayName = "Лише закриваюча квадратна дужка")]
        [DataRow("{1+2}*3", 0, DisplayName = "Фігурні дужки + множення")]
        public void Brackets_NotRound_ReturnsError02(string expr, int expectedPosition)
        {
            Assert.AreEqual(ErrAt(ErrorsExpression.ERROR_02, expectedPosition), Calc(expr));
        }

        [TestMethod]
        public void Brackets_RoundOpen_SquareClose_IsNotAccepted()
        {
            // «(» без парної «)» — квадратна дужка закриваючою не вважається
            Assert.AreEqual(ErrAt(ErrorsExpression.ERROR_01, 0), Calc("(1+2]"));
        }

        [TestMethod]
        public void Brackets_Round_AreAccepted()
        {
            Assert.AreEqual("9", Calc("(1+2)*3"));
        }

        #endregion

        // ==================================================================
        // 4.3.7  Максимальна довжина виразу – 65535 символів
        // ==================================================================
        #region 4.3.7

        [TestMethod]
        public void Length_65535_IsAccepted()
        {
            string expr = ExpressionOfLength(65535);
            Assert.AreEqual(65535, expr.Length);
            Assert.AreEqual("2", Calc(expr));
        }

        [TestMethod]
        public void Length_65536_ReturnsError07()
        {
            string expr = ExpressionOfLength(65536);
            Assert.AreEqual(65536, expr.Length);
            Assert.AreEqual(Err(ErrorsExpression.ERROR_07), Calc(expr));
        }

        [TestMethod]
        public void Length_65537_ReturnsError07()
        {
            string expr = ExpressionOfLength(65537);
            Assert.AreEqual(Err(ErrorsExpression.ERROR_07), Calc(expr));
        }

        [TestMethod]
        public void Length_WayOverLimit_ReturnsError07()
        {
            string expr = ExpressionOfLength(100000);
            Assert.AreEqual(Err(ErrorsExpression.ERROR_07), Calc(expr));
        }

        #endregion
    }
}
