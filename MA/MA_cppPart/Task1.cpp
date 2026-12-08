#include <iostream>
#include <string>
using namespace std;

class Student
{
    private: 
        string name;
        int age;
    public: 
        Student(){
            name = "unknown";
            age = 0;
            cout << "std1 was created" << endl;
        }
        Student(string n, int a){
            name = n;
            age = a;
            cout << "std2 was created" << endl;
        }
        Student(const Student& other){
            name = other.name;
            age = other.age;
            cout << "copy of std2" << endl;
        }
        ~Student() {
            cout << name + " has been removed" << endl;
        }
        void SetName(string n){
            name = n;
        }
};

int main()
{
    Student a("Zheka", 22);
    Student b = a;
    b.SetName("Tolik");
    cout << "main() just ended" << endl;
    return 0;
}