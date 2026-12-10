using System.Collections;
internal class Program
 {
    static void DisplayCourse(List<Courses>course)
    {
        foreach(var item in course)
        {
            item.DisplayCourses();
        }
    }
    static void DisplayTrainee(List<Trainees>trainee)
    {
            foreach(var item in trainee)
        {
            item.DisplayTrainees();
        }
    }
   static void Enroll(List<Courses>courses,List<Trainees>trainees,List<Enrollments>enrollments)
    {
            Console.WriteLine("Enter Trainee ID");
        if(!int.TryParse(Console.ReadLine(),out int traineeid))
        {
            Console.WriteLine("Invaild ID");
            return;
            
        }
            Console.WriteLine("Enter Course ID:");

        int courseid=int.Parse(Console.ReadLine()!);
        bool trainers=trainees.Any(t=>t.uniqueid==traineeid);
        if (trainers == false)
        {
            Console.WriteLine("Trainee not found");
            return;
        }
      var selectedCourse = courses.FirstOrDefault(c=> c.CourseId==courseid);

        if (selectedCourse == null)
        {
            Console.WriteLine("Course not found");
            return;
        }
        bool alreadyenroll=enrollments.Any(e=> e.courseId==courseid&&e.TraineeId==traineeid );
        if (alreadyenroll == true)
        {
            Console.WriteLine("Trainee already enrolled");
            return;
        }
        int enrollcount=enrollments.Count(e=> e.courseId==courseid);
        int availableSeats = selectedCourse.Capacity - enrollcount;
        if (availableSeats > 0)
        {
            Enrollments enrollments1=new Enrollments(traineeid,courseid);
            enrollments.Add(enrollments1);
            Console.WriteLine("Enrollment Successful");
        }
        else
        {
            Console.WriteLine("Course is full");
            return;
        }
    
    } 
     static void Main(string[] args)
    {
        Console.WriteLine("Application Version: 1.0.0");
        Console.WriteLine("================================");
        Console.WriteLine("System Date: " + DateTime.Now.ToString("dd/MM/yyyy"));
        Console.WriteLine("System Time: " + DateTime.Now.ToString("hh:mm tt"));
        Console.WriteLine("================================");
        Console.WriteLine("==============================");
        Console.WriteLine(" Welcome to Course Management");
        Console.WriteLine("==============================");
        Console.WriteLine("Manage your courses and trainees easily!");
        List<Person>people=new List<Person>()
        {
            new Trainees(77,"ali mousa","alimo88@gmail.com"),
            new Trainers(),
        };
        foreach(var person in people)
        {
            person.DisplayRole();
        }
        List<Trainees> trainees =new List<Trainees>()
        {
          new (120,"Faisal ammar","Faisal200@hotmail.com"),
         new (880,"Rabah ammar","Rabah2022@gmail.com"),
       new (990,"emad ammar","emad2022@gmail.com"),


        };
        Courses courses1=new Courses(6,"C++",50,12);
        Courses courses2=new Courses(9,"C#",70,4);
        Courses courses3=new Courses(3,"JAVA",55,5);
        Courses courses4=new Courses(8,"PYTHON",90,14);
        Courses courses5=new Courses(15,"HTML",20,30);
        List<Courses>courses=new List<Courses>();
        courses.Add(courses1);
        courses.Add(courses2);
        courses.Add(courses3);
        courses.Add(courses4);
        courses.Add(courses5);
        var course=courses.OrderBy(c=> c.CourseId);
        foreach(var item in course)
        {
            item.DisplayCourses();
        }
        List<Enrollments>enrollments=new List<Enrollments>();
        Console.WriteLine("===== System Statistics =====");
        Console.WriteLine("Total Courses: " + courses.Count);
        Console.WriteLine("Total Trainees: " + trainees.Count);
        Console.WriteLine("=============================");
        while (true)
        {
                Console.WriteLine("MENU CONSOLE:");  
                Console.WriteLine("1.Courses");
                Console.WriteLine("2.Trainees");
                Console.WriteLine("3.Enrollments");
                Console.WriteLine("4.Report");
                Console.WriteLine("5.Exit");
                Console.WriteLine("Enter your choice:");
            int choice=int.Parse(Console.ReadLine()!);
            switch (choice)
            {
                case 1:
                DisplayCourse(courses);
                break;
                case 2:
                 DisplayTrainee(trainees);
                break;
                case 3:
                Enroll(courses,trainees,enrollments);
                break;
                case 4:
                var enroll=enrollments.GroupBy(e=> e.courseId);
                    foreach (var group in enroll)
                    {
                        Console.WriteLine("CourseId:"+group.Key);
                        Console.WriteLine("Enrolled Trainees"+group.Count());
                    }
                break;
                case 5:
                Console.WriteLine("GoodBye");
                return;
                default:
                Console.WriteLine("Invaild choice");
                break;
            }
        }
       
    }
 }
 class Courses
{
    public int CourseId{get;set;}
    public string title{get;set;}
    public int duration{get;set;}
    private int capacity;
    public Courses(int courseid,string coursetitle,int courseduration,int coursecapacity)
    {
        this.CourseId=courseid;
        this.duration=courseduration;
        this.title=coursetitle;
        if(coursecapacity>0)
        this.capacity=coursecapacity;
        else
        {
            Console.WriteLine("Capacity should be positive");
        }
        
    }
    public int Capacity
    {
        get{return capacity;}
        
    }
    public void DisplayCourses()
    {
        Console.WriteLine("CourseId:"+CourseId);
        Console.WriteLine("Title:"+title);
        Console.WriteLine("Duration:"+duration);
        Console.WriteLine("Capacity:"+capacity);
    }
}
class Trainees : Person
{
    public int uniqueid{get;set;}
    public string name{get;set;}
    public string email{get;set;}
    public Trainees(int id,string traineesname,string traineesemail)
    {
        this.uniqueid=id;
        this.email=traineesemail;
        this.name=traineesname;
    } 
    public void DisplayTrainees()
    {
        Console.WriteLine("UniqueId:"+uniqueid);
        Console.WriteLine("Name:"+name);
        Console.WriteLine("Email:"+email);
    }
    public override void DisplayRole()
    {
        Console.WriteLine("I am Trainee");
    }
}
class Enrollments
{
    public int TraineeId{get;set;}
    public int courseId{get;set;}
    public Enrollments(int tid,int cid)
    {
        this.courseId=cid;
        this.TraineeId=tid; 
    }
        public void DisplayEnrollments()
    {
        Console.WriteLine("TraineeId:"+TraineeId);
        Console.WriteLine("CourseId:"+courseId);
    }
}
class Trainers : Person
{
    public override void DisplayRole()
    {
        Console.WriteLine("I am Trainer");
    }
}
abstract class Person
{
   public int age{get;set;}
   abstract public void DisplayRole();
}
