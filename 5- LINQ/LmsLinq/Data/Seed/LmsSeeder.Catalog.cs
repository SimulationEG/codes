using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static readonly string[] FirstNames =
    [
        "Ahmed", "Mohamed", "Mahmoud", "Omar", "Youssef", "Hassan", "Ali", "Ibrahim", "Khaled", "Mostafa",
        "Tarek", "Amr", "Karim", "Sherif", "Walid", "Bassem", "Hossam", "Ramy", "Nader", "Fady",
        "Sara", "Nour", "Mariam", "Fatma", "Aya", "Hana", "Dina", "Salma", "Yasmin", "Reem",
        "Layla", "Nada", "Heba", "Mona", "Rana", "Farida", "Menna", "Jana", "Malak", "Habiba",
        "Abdullah", "Abdelrahman", "Seif", "Ziad", "Adam", "Yasin", "Hamza", "Marwan", "Adham", "Eyad"
    ];

    private static readonly string[] LastNames =
    [
        "Hassan", "Ali", "Ibrahim", "Mahmoud", "Ahmed", "Mohamed", "Said", "Farouk", "Nabil", "Osman",
        "Gamal", "Fathy", "Saleh", "Kamel", "Rashid", "Zaki", "Mansour", "Adel", "Samir", "Hegazy",
        "Younis", "Shawky", "Abdelaziz", "Metwally", "ElSayed", "ElDin", "Soliman", "Gaber", "Radwan", "Saber",
        "Nasr", "Ashraf", "Hamdy", "Fouad", "Shehata", "Bayoumi", "Khalil", "Nassar", "Ezzat", "Lotfy"
    ];

    private static readonly string[] Cities =
    [
        "Cairo", "Giza", "Alexandria", "Mansoura", "Tanta", "Zagazig", "Assiut", "Sohag",
        "Minya", "Ismailia", "Port Said", "Suez", "Damietta", "Beni Suef", "Fayoum"
    ];

    private static readonly (string Code, string Name, string[] Courses)[] Departments =
    [
        ("CS", "Computer Science",
        [
            "Introduction to Programming", "Object-Oriented Programming", "Data Structures",
            "Algorithms Analysis", "Operating Systems", "Computer Architecture",
            "Database Systems", "Software Design Patterns", "Compilers", "Theory of Computation",
            "Parallel Computing", "Distributed Systems", "Computer Graphics", "Human-Computer Interaction",
            "Mobile Application Development", "Web Engineering"
        ]),
        ("IS", "Information Systems",
        [
            "Introduction to Information Systems", "Systems Analysis and Design", "Business Process Modeling",
            "Enterprise Systems", "Data Warehousing", "Business Intelligence",
            "IT Project Management", "Requirements Engineering", "ERP Systems", "CRM Systems",
            "Information Security Management", "Digital Transformation", "E-Commerce Systems", "IT Governance",
            "Knowledge Management", "Decision Support Systems"
        ]),
        ("SE", "Software Engineering",
        [
            "Software Engineering Fundamentals", "Agile Development", "Software Testing",
            "DevOps Practices", "Software Architecture", "Clean Code and Refactoring",
            "CI/CD Pipelines", "API Design", "Microservices", "Cloud-Native Applications",
            "Software Quality Assurance", "Secure Coding", "Product Management for Engineers", "UI Engineering",
            "Legacy Modernization", "Observability and Monitoring"
        ]),
        ("AI", "Artificial Intelligence",
        [
            "Introduction to AI", "Machine Learning", "Deep Learning",
            "Natural Language Processing", "Computer Vision", "Reinforcement Learning",
            "Neural Networks", "AI Ethics", "Prompt Engineering", "MLOps",
            "Recommender Systems", "Speech Recognition", "Generative AI", "Knowledge Graphs",
            "AI for Business", "Robotics Fundamentals"
        ]),
        ("IT", "Information Technology",
        [
            "Computer Networks", "Network Security", "Cloud Computing",
            "System Administration", "Virtualization", "Linux Administration",
            "Windows Server", "Wireless Networks", "IoT Systems", "Storage Technologies",
            "IT Service Management", "Helpdesk Operations", "Identity and Access Management", "Endpoint Security",
            "Scripting for IT", "Infrastructure as Code"
        ]),
        ("DS", "Data Science",
        [
            "Statistics for Data Science", "Python for Data Analysis", "Data Visualization",
            "SQL for Analytics", "Big Data Technologies", "Feature Engineering",
            "Time Series Analysis", "A/B Testing", "Data Mining", "ETL Pipelines",
            "Spark and Distributed Data", "Data Ethics", "Marketing Analytics", "Financial Analytics",
            "Geospatial Analytics", "Experiment Design"
        ]),
        ("CY", "Cybersecurity",
        [
            "Cybersecurity Fundamentals", "Ethical Hacking", "Cryptography",
            "Network Defense", "Web Application Security", "Malware Analysis",
            "Digital Forensics", "SOC Operations", "Threat Intelligence", "Secure Network Design",
            "Cloud Security", "Identity Security", "Incident Response", "Risk Assessment",
            "Compliance and Governance", "Penetration Testing Lab"
        ]),
        ("BA", "Business Administration",
        [
            "Principles of Management", "Financial Accounting", "Marketing Principles",
            "Organizational Behavior", "Operations Management", "Business Law",
            "Entrepreneurship", "Strategic Management", "Human Resources", "Managerial Economics",
            "Supply Chain Management", "International Business", "Consumer Behavior", "Digital Marketing",
            "Corporate Finance", "Business Analytics for Managers"
        ])
    ];

    private static readonly string[] ProgramTracks =
    [
        "Undergraduate Bachelor", "Credit-Hour Bachelor", "Professional Diploma"
    ];

    private static readonly string[] AcademicTitles =
    [
        "Teaching Assistant", "Lecturer", "Assistant Professor", "Associate Professor", "Professor"
    ];

    private static readonly string[] AnnouncementTemplates =
    [
        "Midterm schedule is posted. Please check the section board.",
        "Assignment deadline extended by 48 hours.",
        "Lab session moved to Hall B tomorrow.",
        "Guest lecture this Thursday — attendance is recommended.",
        "Quiz next week covers modules 1-3 only.",
        "Please submit project proposals before Friday 23:59.",
        "Office hours added on Sunday 12:00-14:00.",
        "Make-up session for students who missed Week 2 lab."
    ];

    private static readonly (string Prompt, string[] Choices, int CorrectIndex)[] QuestionBank =
    [
        ("Which data structure uses FIFO order?", ["Queue", "Stack", "Tree", "Graph"], 0),
        ("What does OOP stand for?", ["Object-Oriented Programming", "Open Operating Process", "Optional Output Pipeline", "Ordered Object Protocol"], 0),
        ("Which HTTP method is typically idempotent for updates?", ["PUT", "POST", "CONNECT", "TRACE"], 0),
        ("In SQL, which clause filters groups?", ["HAVING", "WHERE", "ORDER BY", "FROM"], 0),
        ("Which normal form removes transitive dependencies?", ["3NF", "1NF", "2NF", "0NF"], 0),
        ("What is the time complexity of binary search on a sorted array?", ["O(log n)", "O(n)", "O(n log n)", "O(1)"], 0),
        ("Which Git command creates a new branch?", ["git checkout -b", "git push", "git merge", "git stash"], 0),
        ("Which layer sits closest to the user in OSI?", ["Application", "Transport", "Network", "Physical"], 0),
        ("What does ACID mean in databases?", ["Atomicity Consistency Isolation Durability", "Access Control Identity Domain", "Array Cache Index Disk", "Async Compute Inbound Delivery"], 0),
        ("Which algorithm finds shortest paths with non-negative weights?", ["Dijkstra", "DFS", "Bubble Sort", "Kruskal"], 0),
        ("What is overfitting?", ["Model fits training data too closely and generalizes poorly", "Model underuses features", "Dataset is too small only", "Loss is always zero"], 0),
        ("Which activation is common in deep networks?", ["ReLU", "Bubble", "FIFO", "CRC"], 0),
        ("What does CI/CD emphasize?", ["Continuous integration and delivery", "Central inventory control", "Code indentation checks only", "Client invoice drafting"], 0),
        ("Which port is default for HTTPS?", ["443", "80", "22", "21"], 0),
        ("What is a primary key?", ["Unique identifier for a row", "Foreign table alias", "Temporary index", "Nullable duplicate column"], 0),
        ("Which test checks a single function in isolation?", ["Unit test", "Load test", "UAT", "Chaos test"], 0),
        ("What does REST typically use for resource identity?", ["URI", "Cookie only", "MAC address", "Thread id"], 0),
        ("Which structure is LIFO?", ["Stack", "Queue", "Heap set", "Ring buffer only"], 0),
        ("What is polymorphism?", ["Same interface, different implementations", "One class only", "No inheritance", "Private fields only"], 0),
        ("Which join returns matching rows from both tables?", ["INNER JOIN", "CROSS JOIN only", "FULL without match requirement", "SELF without key"], 0),
        ("What is the purpose of an index?", ["Speed up lookups", "Encrypt rows", "Delete duplicates automatically", "Replace foreign keys"], 0),
        ("Which protocol is connection-oriented?", ["TCP", "UDP", "ICMP only", "ARP only"], 0),
        ("What does MVC separate?", ["Model View Controller concerns", "Memory virtual cache", "Multi version concurrency only", "Main vendor contracts"], 0),
        ("Which metric is used for classification imbalance often?", ["F1-score", "RMSE only", "MAE only", "FPS"], 0),
        ("What is XSS?", ["Cross-site scripting", "Extra secure socket", "XML schema sync", "Xamarin style sheet"], 0),
        ("Which cloud model provides raw VMs?", ["IaaS", "SaaS", "PaaS only", "FaaS only"], 0),
        ("What does LINQ stand for?", ["Language Integrated Query", "Linear Indexed Queue", "Local In-memory Graph", "Layered Interface Notation"], 0),
        ("Which collection preserves insertion order and uniqueness in .NET?", ["HashSet does uniqueness not order; Ordered set patterns vary", "Queue only", "Stack only", "LinkedList only uniqueness"], 0),
        ("What is a foreign key?", ["Reference to another table's key", "Always unique primary", "Encrypted column", "Temporary variable"], 0),
        ("Which sorting algorithm is typically O(n log n) average?", ["Merge sort", "Bubble sort", "Bogosort", "Sleep sort"], 0)
    ];

    private static readonly string[] QuizThemes =
    [
        "Week {0} Quick Check", "Concept Drill #{0}", "Lab Checkpoint {0}",
        "Pop Quiz {0}", "Practice Set {0}", "Review Quiz {0}",
        "Module {0} Assessment", "Skill Check {0}", "Warm-up Quiz {0}",
        "Challenge Quiz {0}"
    ];

    private static readonly char[] Days = ['M', 'T', 'W', 'R', 'F', 'S'];
    private static readonly string[] Halls =
    [
        "Hall A1", "Hall A2", "Hall B1", "Hall B2", "Lab 101", "Lab 102", "Lab 201",
        "Smart Room 3", "Auditorium 1", "Seminar 4", "Studio 2", "Workshop C"
    ];
}
