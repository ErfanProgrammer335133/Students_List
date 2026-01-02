using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Students_List
{
    class Program
    {
        public interface IStudent
        {
            string name { get; set; }
            int age { get; set; }
            float average { get; set; }
            string stuId { get; set; }

        }
        public class Student : IStudent
        {
            public string name { get; set; }
            public int age { get; set; }
            public float average { get; set; }
            public string stuId { get; set; }

            public Student(string name , int age , float average , string stuId)
            {
                this.name = name;
                this.age = age;
                this.average = average;
                this.stuId = stuId;
            }
        }
        public class Node
        {
            private Student student;
            private Node next;

            public Student Student
            {
                get
                {
                    return student;
                }
                set
                {
                    student = value;
                }
            }
            public Node Next
            {
                get
                {
                    return next;
                }
                set
                {
                    next = value;
                }
            }
            public Node(Student student, Node next)
            {
                this.Student = student;
                this.Next = next;
            }
            public Node() { }
        }

        public class Students
        {
            private Node first;
            private Node last;
            private int count;
            public Students()
            {
                first = null;
                last = null;
                count = 0;
            }
            public Node SearchStudent(string stuId, out Node q)
            {
                q = null;
                if (stuId == first.Student.stuId)
                    return first;
                Node p = first;
                while (p.Next != null && p.Student.stuId != stuId)
                {
                    if (p.Next.Student.stuId == stuId)
                    {
                        q = p;
                        return p.Next;
                    }
                    p = p.Next;
                }
                return null;
            }
            public void AddStudent(Student newStudent)
            {
                Node p = new Node(newStudent, null);

                if (first == null)
                {
                    first = p;
                    last = p;
                    count++;
                    return;
                }
                Node x;
                Node search = SearchStudent(newStudent.stuId , out x);
                if (search != null)
                    throw new Exception("Student currently exist ...");
                last.Next = p;
                last = p;
                count++;
            }

            public Student DeleteStudent(string stuId)
            {
                if(first == null)
                    throw new InvalidOperationException("There is no student in list ...");
                Node q;
                Node p = SearchStudent(stuId , out q);
                if(p == null)
                    throw new InvalidOperationException("There is no any student with this student id in list ...");
                Student ret;
                if(p == first)
                {
                    ret = first.Student;
                    first = first.Next;
                    count--;
                    return ret;
                }
                ret = p.Student;
                q.Next = p.Next;
                last = q;
                count--;
                return p.Student;
            }

            public void Print()
            {
                if(first == null)
                {
                    Console.WriteLine("There is no student ...");
                    return;
                }
                Node p = first;
                while(p != null)
                {
                    Console.WriteLine($"Name : {p.Student.name}\nStudent id : {p.Student.stuId}\nAge : {p.Student.age}\nAverage : {p.Student.average}");
                    Console.WriteLine("------------------------------------------------------------------------");
                    p = p.Next;
                }
            }
        }
        static void Main(string[] args)
        {
            char input;
            string name, student_id;
            int age;
            float average;
            Students students = new Students();
            do
            {
                Console.WriteLine("1. Add student\n2. Delete Student\n3.Print all the students\n4. Search student\n5. Exit");
                input = char.Parse(Console.ReadLine());
                switch (input)
                {
                    case '1':
                        {
                            Console.Clear();
                            Console.Write("Enter students name : ");
                            name = Console.ReadLine();
                            Console.Write("\nEnter students ID : ");
                            student_id = Console.ReadLine();
                            Console.Write("\nEnter students age : ");
                            age = Convert.ToInt32(Console.ReadLine());
                            Console.Write("\nEnter students average : ");
                            average = Convert.ToSingle(Console.ReadLine());
                            try
                            {
                                students.AddStudent(new Student(name, age, average, student_id));
                                Console.WriteLine("\n\nStudent added successfully ...");
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Studet currently exist ...");
                            }
                            Console.WriteLine("Enter any key to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    case '2':
                        {
                            Console.Clear();
                            Console.Write("Enter student ID : ");
                            student_id = Console.ReadLine();
                            Console.WriteLine();
                            try
                            {
                                students.DeleteStudent(student_id);
                                Console.WriteLine("Student removed successfully ...");
                            }catch(Exception)
                            {
                                Console.WriteLine("The list is empty or that student does not exist ...");
                            }
                            Console.WriteLine("Enter any key to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    case '3':
                        {
                            Console.Clear();
                            students.Print();
                            Console.WriteLine("Enter any key to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    case '4':
                        {
                            Console.Clear();
                            Console.Write("Enter student ID : ");
                            student_id = Console.ReadLine();
                            Node k;
                            Student search = students.SearchStudent(student_id , out k).Student;
                            if(search == null)
                                Console.WriteLine("This student does not exist ...");
                            else
                                Console.WriteLine($"Students value :/nName : {search.name}\nAge : {search.age}\nAverage : {search.average}\nStudent ID ; {search.stuId}");
                            Console.WriteLine("Enter any key to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    case '5':
                        {
                            Console.Clear();
                            Console.WriteLine("Happy to see you");
                            Console.WriteLine("Enter any key to end ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    default:
                        {
                            Console.Clear();
                            Console.WriteLine("Invalid value");
                            Console.WriteLine("Enter any key to end ...");
                            return;
                        }
                }
            } while (input != '5');
            Console.ReadKey();
        }
    }
}
