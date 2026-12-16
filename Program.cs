Console.WriteLine("Банковский счёт");

double balance = 1000;
Console.WriteLine($"Начальный баланс: {balance}");

balance += 500; // пополнение
Console.WriteLine($"После пополнения на 500: {balance}");

balance -= 200; // покупка
Console.WriteLine($"После покупки на 200: {balance}");

balance *= 1.05; // начисление 5% процентов
Console.WriteLine($"После начисления 5%: {balance}");

balance /= 2; // разделили счёт пополам с партнёром
Console.WriteLine($"После деления пополам: {balance}");

Console.WriteLine();
Console.WriteLine("Постфикс vs префикс");

int lessonNumber = 1;
Console.WriteLine($"lessonNumber++ выводит: {lessonNumber++}");
Console.WriteLine($"После этого lessonNumber = {lessonNumber}");

int weekNumber = 1;
Console.WriteLine($"++weekNumber выводит: {++weekNumber}");
Console.WriteLine($"После этого weekNumber = {weekNumber}");

Console.WriteLine();
Console.WriteLine("Практическая ловушка");

int attempts = 0;
Console.WriteLine($"Попытка №{++attempts}");
Console.WriteLine($"Попытка №{++attempts}");
Console.WriteLine($"Всего попыток: {attempts}");

Console.WriteLine();
Console.WriteLine("Операторы сравнения");

double myGrade = 4.6;
double passingGrade = 4.0;
int myAge = 20;
int votingAge = 18;

bool isPassing = myGrade >= passingGrade;
bool isExactAge = myAge == votingAge;
bool canVote = myAge >= votingAge;
bool isNotFailing = myGrade != 2.0;

Console.WriteLine($"Балл {myGrade} >= {passingGrade}: {isPassing}");
Console.WriteLine($"Возраст {myAge} == {votingAge}: {isExactAge}");
Console.WriteLine($"Возраст {myAge} >= {votingAge} (может голосовать): {canVote}");
Console.WriteLine($"Балл {myGrade} != 2.0 (не двойка): {isNotFailing}");

Console.WriteLine();
Console.WriteLine("Логические операторы");

bool hasPassingGrade = true;
bool hasAttendance = false;
bool hasDebt = true;

bool canGetScholarship = hasPassingGrade && hasAttendance;
bool canRetakeExam = hasPassingGrade || hasAttendance;
bool isDebtFree = !hasDebt;

Console.WriteLine($"Может получить стипендию (оценка И посещаемость): {canGetScholarship}");
Console.WriteLine($"Может пересдать (оценка ИЛИ посещаемость): {canRetakeExam}");
Console.WriteLine($"Нет долгов: {isDebtFree}");

Console.WriteLine();
Console.WriteLine("Короткое замыкание");

bool CheckAndPrint(string label, bool value)
{
    Console.WriteLine($"  Вычисляется: {label}");
    return value;
}

Console.WriteLine("Проверяем && (первый операнд false):");
bool resultAnd = CheckAndPrint("A", false) && CheckAndPrint("B", true);
Console.WriteLine($"Результат: {resultAnd}");

Console.WriteLine();
Console.WriteLine("Проверяем || (первый операнд true):");
bool resultOr = CheckAndPrint("C", true) || CheckAndPrint("D", false);
Console.WriteLine($"Результат: {resultOr}");

Console.WriteLine();
Console.WriteLine("Приоритет операций");

int resultNoParens = 2 + 3 * 4;
int resultWithParens = (2 + 3) * 4;
Console.WriteLine($"2 + 3 * 4       = {resultNoParens}");
Console.WriteLine($"(2 + 3) * 4     = {resultWithParens}");

bool logicResult = 5 > 3 && 2 < 4 || false;
bool logicResultParens = (5 > 3 && 2 < 4) || false;
Console.WriteLine($"5>3 && 2<4 || false     = {logicResult}");
Console.WriteLine($"(5>3 && 2<4) || false   = {logicResultParens}");

Console.WriteLine();
Console.WriteLine("Приёмная комиссия");

Console.Write("Введите средний балл аттестата: ");
double averageGrade = double.Parse(Console.ReadLine());

Console.Write("Введите баллы за экзамен (0-100): ");
int examScore = int.Parse(Console.ReadLine());

Console.Write("Есть льгота? (1 - да, 0 - нет): ");
int benefitInput = int.Parse(Console.ReadLine());
bool hasBenefit = (benefitInput == 1);

// TODO 1: hasGoodCertificate = true, если averageGrade >= 4.0
bool hasGoodCertificate = averageGrade >= 4.0;

// TODO 2: hasGoodExam = true, если examScore >= 60
bool hasGoodExam = examScore >= 60;

// TODO 3: isEligibleByRules = true, если (hasGoodCertificate И hasGoodExam) ИЛИ hasBenefit
bool isEligibleByRules = (hasGoodCertificate && hasGoodExam) || hasBenefit;

// TODO 4: итоговый балл = средний балл * 10, а затем прибавляем баллы экзамена через +=
double totalScore = averageGrade * 10;
totalScore += examScore;

Console.WriteLine();
Console.WriteLine("Результат");
Console.WriteLine($"Хороший аттестат (>= 4.0): {hasGoodCertificate}");
Console.WriteLine($"Хороший экзамен (>= 60): {hasGoodExam}");
Console.WriteLine($"Льгота: {hasBenefit}");
Console.WriteLine($"Проходит по правилам: {isEligibleByRules}");
Console.WriteLine($"Итоговый балл: {totalScore}");

// самостоятельные задания

Console.WriteLine();
Console.WriteLine("Задание 1: Чётное или нечётное");

Console.Write("Введите целое число: ");
int number = int.Parse(Console.ReadLine());
bool isEven = (number % 2 == 0);

Console.WriteLine($"Число {number} чётное: {isEven}");

Console.WriteLine();
Console.WriteLine("Задание 2: Инкремент в выражении");

// Пример 1: присваивание другой переменной
int apples = 5;
int basketA = apples++; // сначала в basketA попадёт старое значение 5, затем apples станет 6
int basketB = ++apples; // сначала apples увеличится до 7, затем 7 попадёт в basketB
Console.WriteLine($"Пример 1 (присваивание): basketA = {basketA}, basketB = {basketB}, итого apples = {apples}");

// Пример 2: участие в арифметическом выражении
int points = 10;
int scorePost = points++ * 2; // умножается старое значение 10 на 2 (= 20), потом points становится 11
int scorePre = ++points * 2;  // points сначала растёт до 12, затем умножается на 2 (= 24)
Console.WriteLine($"Пример 2 (умножение): scorePost = {scorePost}, scorePre = {scorePre}, итого points = {points}");

// Пример 3: передача в сравнение
int level = 3;
bool checkPost = (level++ == 4); // сравнивается старое значение 3 == 4 (False), затем level становится 4
bool checkPre = (++level == 5);  // level сразу становится 5, затем 5 == 5 (True)
Console.WriteLine($"Пример 3 (сравнение): checkPost = {checkPost}, checkPre = {checkPre}, итого level = {level}");

Console.WriteLine();
Console.WriteLine("Задание 3: Калькулятор скидки");

Console.Write("Введите сумму покупки: ");
double purchaseAmount = double.Parse(Console.ReadLine());

Console.Write("Есть карта постоянного клиента? (1 - да, 0 - нет): ");
bool hasLoyaltyCard = (int.Parse(Console.ReadLine()) == 1);

Console.Write("Введите количество товаров в чеке: ");
int itemsCount = int.Parse(Console.ReadLine());

bool isBigOrder = (purchaseAmount >= 3000) && (itemsCount >= 3);
bool eligibleForDiscount = isBigOrder || hasLoyaltyCard;

Console.WriteLine($"Сумма >= 3000 и товаров >= 3: {isBigOrder}");
Console.WriteLine($"Есть карта клиента: {hasLoyaltyCard}");
Console.WriteLine($"Скидка положена: {eligibleForDiscount}");
