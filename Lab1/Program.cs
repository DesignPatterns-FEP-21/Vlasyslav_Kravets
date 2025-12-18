using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace Lab1
{
    public class Bill
    {
        public double limitingAmount;
        public double currentDebt;

        public Bill(double limitingAmount)
        {
            this.limitingAmount = limitingAmount;   
            this.currentDebt = 0.0;
        }

        public bool check(double amount)
        {
            return (this.currentDebt + amount) <= this.limitingAmount;
        }

        public void add(double amount)
        {
            if (check(amount))
            {
                this.currentDebt += amount;
            }
        }

        public void pay(double amount)
        {
            this.currentDebt -= amount;
            if (this.currentDebt < 0.0)
                this.currentDebt = 0.0;
        }   

        public void changeTheLimit(double amount)
        {
            this.limitingAmount = amount;
        }

        public double getLimitingAmount()
        {
            return this.limitingAmount;
        }

        public double getCurrentDebt()
        {
            return this.currentDebt;
        }
    }

    public class Operator
    {
        public int ID;
        public string Name = string.Empty;
        public double talkingCharge;
        public double messageCost;
        public double networkCharge;
        public int discountRate;

        public Operator(int ID, string name, double talkingCharge, double messageCost, double networkCharge, int discountRate)
        {
            this.ID = ID;
            this.Name = name;
            this.talkingCharge = talkingCharge;
            this.messageCost = messageCost;
            this.networkCharge = networkCharge;
            this.discountRate = discountRate;
        }

        public double calculateTalkingCost(int minute, Customer customer)
        {
            double cost = minute * this.talkingCharge;
            if (customer.age < 18 || customer.age > 65)
            {
                cost = cost - cost * this.discountRate / 100.0;
            }
            return cost;
        }

        public double calculateMessageCost(int quantity, Customer customer, Customer other)
        {
            double cost = quantity * this.messageCost;
            if (customer.operators != null && other.operators != null &&
                customer.operators.Length > 0 && other.operators.Length > 0)
            {
                Operator? custOp = customer.operators[0];
                Operator? otherOp = other.operators[0];
                if (custOp != null && otherOp != null && custOp.ID == otherOp.ID)
                {
                    cost = cost - cost * this.discountRate / 100.0;
                }
            }
            return cost;
        }

        public double calculateNetworkCost(double amount)
        {
            return amount * this.networkCharge;
        }

        public double getTalkingCharge() { return this.talkingCharge; }
        public void setTalkingCharge(double value) { this.talkingCharge = value; }

        public double getMessageCost() { return this.messageCost; }
        public void setMessageCost(double value) { this.messageCost = value; }

        public double getNetworkCharge() { return this.networkCharge; }
        public void setNetworkCharge(double value) { this.networkCharge = value; }

        public int getDiscountRate() { return this.discountRate; }
        public void setDiscountRate(int value) { this.discountRate = value; }
    }

    public class Customer
    {
        public int ID;
        public string name = string.Empty;
        public int age;
        public Operator[]? operators;
        public Bill[]? bills;

        public Customer(int ID, string name, int age, Operator[] operators, Bill[] bills, double limitingAmount)
        {
            this.ID = ID;
            this.name = name;
            this.age = age;
            this.operators = operators;
            this.bills = bills;
        }

      public void talk(int minute, Customer other, int operatorIndex)
         {
            if (this.operators == null || operatorIndex >= this.operators.Length) return;
            if (this.bills == null || this.bills.Length == 0) return;
            Operator? op = this.operators[operatorIndex];
            if (op == null) return;
            double cost = op.calculateTalkingCost(minute, this);
            Bill? bill = this.bills[0];
            if (bill != null && bill.check(cost)) bill.add(cost);
         }

        public void message(int quantity, Customer other)
        {
            if (this.operators == null || this.operators.Length == 0) return;
            if (this.bills == null || this.bills.Length == 0) return;
            Operator? op = this.operators[0];
            if (op == null) return;
            double cost = op.calculateMessageCost(quantity, this, other);
            Bill? bill = this.bills[0];
            if (bill != null && bill.check(cost)) bill.add(cost);
        }

        public void connection(double amount)
        {
            if (this.operators == null || this.operators.Length == 0) return;
            if (this.bills == null || this.bills.Length == 0) return;
            Operator? op = this.operators[0];
            if (op == null) return;
            double cost = op.calculateNetworkCost(amount);
            Bill? bill = this.bills[0];
            if (bill != null && bill.check(cost)) bill.add(cost);
        }

        public int getAge() { return this.age; }
        public void setAge(int age) { this.age = age; }

        public Operator[]? getOperators() { return this.operators; }
        public void setOperators(Operator[] ops) { this.operators = ops; }

        public Bill[]? getBills() { return this.bills; }
        public void setBills(Bill[] bs) { this.bills = bs; }
    }

    class Program
{
        static void Main(string[] args)
        {
            string jsonPath = "data.json";
            if (args.Length > 0) jsonPath = args[0];
            if (!File.Exists(jsonPath)) return;

            string json = File.ReadAllText(jsonPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            DataModel? data = JsonSerializer.Deserialize<DataModel>(json, options);
            if (data == null || data.operators == null || data.customers == null) return;

            Operator[] operators = new Operator[data.operators.Length];
            Customer[] customers = new Customer[data.customers.Length];
            Bill[] bills = new Bill[data.customers.Length];

            foreach (var opModel in data.operators)
            {
                operators[opModel.ID] = new Operator(opModel.ID, opModel.Name ?? "", opModel.TalkingCharge, opModel.MessageCost, opModel.NetworkCharge, opModel.DiscountRate);
            }

            foreach (var custModel in data.customers)
            {
                Bill bill = new Bill(custModel.BillLimit);
                Operator opForCust = operators[custModel.OperatorID];
                Operator[] custOps = new Operator[] { opForCust };
                Bill[] custBills = new Bill[] { bill };
                Customer customer = new Customer(custModel.ID, custModel.Name ?? "", custModel.Age, custOps, custBills, custModel.BillLimit);
                customers[customer.ID] = customer;
                bills[customer.ID] = bill;
            }

            Customer vlad = customers[0];
            Customer uliana = customers[1];
            Customer ivan = customers[2];

            vlad.talk(10, uliana, 1);
            uliana.message(5, vlad);
            vlad.connection(2.5);
            ivan.message(5, vlad);


            Console.WriteLine($"{vlad.name} debt: {vlad.bills![0].getCurrentDebt()} / {vlad.bills[0].getLimitingAmount()}");
            Console.WriteLine($"{uliana.name} debt: {uliana.bills![0].getCurrentDebt()} / {uliana.bills[0].getLimitingAmount()}");
            Console.WriteLine($"{ivan.name} debt: {ivan.bills![0].getCurrentDebt()} / {ivan.bills[0].getLimitingAmount()}");
    }
}

    public class DataModel
    {
        public OperatorModel[]? operators { get; set; }
        public CustomerModel[]? customers { get; set; }
    }

    public class OperatorModel
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public double TalkingCharge { get; set; }
        public double MessageCost { get; set; }
        public double NetworkCharge { get; set; }
        public int DiscountRate { get; set; }
    }

    public class CustomerModel
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public int OperatorID { get; set; }
        public double BillLimit { get; set; }
    }
}
