// See https://aka.ms/new-console-template for more information
using StrategyPattern.ConcreteStrategies;
using StrategyPattern.Context;

Console.WriteLine("Strategy Pattern UseCase 1!");

var credictCardPayment = new PaymentProcessor(new CredictCardPaymentStrategy());
credictCardPayment.ProcessPayment(100.0m);

var payPalPayment = new PaymentProcessor(new PaypalPaymentStrategy());
payPalPayment.ProcessPayment(200.0m);

var cryptoPayment = new PaymentProcessor(new CryptoPaymentStrategy());
cryptoPayment.ProcessPayment(800.0m);