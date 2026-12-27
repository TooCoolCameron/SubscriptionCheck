// Declaring variables and setting up random
Random random = new Random();
int daysUntilEnded = random.Next(12);
int discountPercentage = 0;

// If else statements checking how long there is until the subscription ends
if (daysUntilEnded == 0) {
Console.WriteLine("Your subscription has ended! We hope to see you come back with us! We are offering you a 30% discount for renewal today!");
discountPercentage += 30;
}
else if(daysUntilEnded == 1) {
Console.WriteLine($"Your subscription ends in {daysUntilEnded} days! Renew today or lose it!"); 
discountPercentage += 20;
}
else if (daysUntilEnded <= 5) {
Console.WriteLine("You have a few days left! Make sure to renew your subscription!");
discountPercentage += 10;
}
else if (daysUntilEnded <= 10) {
Console.WriteLine("You have a while before your subscription ends! Thanks for using our services and we hope to see you come back!");
}

// Check if they have a discount percentage higher than 0% and if they do send a prompt that they have a discount they can use
if (discountPercentage > 0) {
Console.WriteLine($"You unlocked {discountPercentage}% off! We hope to see you use it and come back!");
}