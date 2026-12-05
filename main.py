class Food:
    def __init__(self, name, nutrition):
        self.name = name
        self.nutrition = nutrition


class Toy:
    def __init__(self, name, fun):
        self.name = name
        self.fun = fun


class Status:
    def __init__(self):
        self.hunger = 50
        self.fun = 50
        self.energy = 100

    def display_status(self):
        print(f"Hunger: {self.hunger}/100")
        print(f"Fun: {self.fun}/100")
        print(f"Energy: {self.energy}/100")


class Pet:
    def __init__(self, name, species):
        self.name = name
        self.species = species
        self.status = Status()

    def feed(self, food):
        self.status.hunger = max(0, self.status.hunger - food.nutrition)
        print(f"{self.name} ate {food.name}!")

    def play(self, toy):
        if self.status.energy >= 10:
            self.status.fun = min(100, self.status.fun + toy.fun)
            self.status.energy = max(0, self.status.energy - 10)
            print(f"{self.name} played with {toy.name}!")
        else:
            print(f"{self.name} is too tired to play.")

    def pass_time(self):
        self.status.hunger = min(100, self.status.hunger + 10)
        self.status.fun = max(0, self.status.fun - 10)
        self.status.energy = min(100, self.status.energy + 15)
        print("Time has passed.")

    def display_info(self):
        print(f"\nPet: {self.name}")
        print(f"Species: {self.species}")
        self.status.display_status()


# ---------- Main Program ----------

if __name__ == "__main__":

    # Create food and toys
    food1 = Food("Pet Food", 30)
    toy1 = Toy("Ball", 25)

    # Create a pet
    pet1 = Pet("Max", "Dog")

    # Display initial information
    print("Initial Pet Information:")
    pet1.display_info()

    print("\nFeeding the pet:")
    pet1.feed(food1)
    pet1.display_info()

    print("\nPlaying with the pet:")
    pet1.play(toy1)
    pet1.display_info()

    print("\nAfter some time:")
    pet1.pass_time()
    pet1.display_info()
    