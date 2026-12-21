namespace StarLink;

public sealed record SeedAttachment(string ResourceId, string FileName, string Content);

public static class LegacySeed
{
    public static PlatformData Seed()
    {
        var profiles = new List<Profile>
        {
            new() { Id="you", Name="Alex Rivera", School="Mabini Integrated School", Region="CALABARZON", Subject="Science", Bio="STEM educator sharing hands-on science activities and classroom research." },
            new() { Id="p2", Name="Maria Santos", School="Rizal National High School", Region="NCR", Subject="Mathematics", Bio="Exploring inclusive numeracy and practical lesson design for large public school sections." },
            new() { Id="p3", Name="Jose Dela Cruz", School="Cebu City Science High School", Region="Central Visayas", Subject="Science", Bio="Building local STEM partnerships and inquiry-based learning." },
            new() { Id="p4", Name="Liza Mendoza", School="Davao City National High School", Region="Davao Region", Subject="English", Bio="Sharing literacy projects, local oral histories, and peer mentoring resources." },
            new() { Id="p5", Name="Ramon Flores", School="Baguio City National High School", Region="Cordillera Administrative Region", Subject="Technology and Livelihood Education", Bio="Connecting classroom innovation with community livelihoods and practical skills." },
            new() { Id="p6", Name="Ana Reyes", School="Iloilo National High School", Region="Western Visayas", Subject="Mathematics", Bio="Teacher researcher focused on collaborative problem solving and peer coaching." }
        };
        var resources = new List<Resource>
        {
            new() { Id="r1", Title="Low-cost water quality investigation", Subject="Science", Region="CALABARZON", Type="Action research", Author="Alex Rivera", GradeLevel="Grade 8", Language="English", Requirements="Offline, Local materials", License="CC BY 4.0", DownloadCount=42, Summary="A classroom-ready investigation using locally available materials to explore water quality, turbidity, pH indicators, and evidence collection." },
            new() { Id="r2", Title="Number talks for mixed-ability classes", Subject="Mathematics", Region="NCR", Type="Lesson plan", Author="Maria Santos", GradeLevel="Grade 6", Language="English / Filipino", Requirements="Offline, Large class, Low-print", License="CC BY 4.0", DownloadCount=68, Summary="A 12-minute daily mental math routine that invites quieter learners to explain different ways of solving the same problem in 45+ student classrooms." },
            new() { Id="r3", Title="Community stories as reading material", Subject="English", Region="Davao Region", Type="Teaching resource", Author="Liza Mendoza", GradeLevel="Grade 5", Language="English / Cebuano", Requirements="Offline, Local materials, Low-print", License="CC BY-SA 4.0", DownloadCount=37, Summary="A step-by-step guide for building comprehension and fluency lessons from family stories and oral histories in the local barangay." },
            new() { Id="r4", Title="School garden data notebook", Subject="Science", Region="Central Visayas", Type="Extension project", Author="Jose Dela Cruz", GradeLevel="Grade 7", Language="English", Requirements="Offline, Local materials", License="CC BY 4.0", DownloadCount=29, Summary="Student observation sheets for tracking Gulayan sa Paaralan plant growth, graphing trends, and presenting findings to the school community." },
            new() { Id="r5", Title="Peer coaching circle starter kit", Subject="Professional learning", Region="Western Visayas", Type="Guide", Author="Ana Reyes", GradeLevel="All grades", Language="English / Filipino", Requirements="Offline, Low-print", License="CC0", DownloadCount=54, Summary="Facilitation prompts, observation norms, and a 45-minute agenda for a teacher-led monthly LAC (Learning Action Cell) practice-sharing circle." }
        };
        var topics = new List<Topic>
        {
            new() { Id="t1", Title="What worked for you in a low-bandwidth science lesson?", Body="I'm planning an inquiry activity for learners with intermittent internet access. What offline materials or routines have worked well in your class?", Region="CALABARZON", Author="Alex Rivera", Tags="science, offline, inquiry", Replies=[new() { Id="x1", Author="Jose Dela Cruz", Body="We prepared printed observation cards and used a shared class notebook so learners could compare results the next day without needing phones.", CreatedAt=DateTimeOffset.UtcNow.AddHours(-18) }] },
            new() { Id="t2", Title="Sharing numeracy activities for large classes", Body="Looking for practical ways to hear from more learners during a short number talk in a 50-student section. What routines do you use?", Region="NCR", Author="Maria Santos", Tags="mathematics, large-class, numeracy", Replies=[new() { Id="x2", Author="Ana Reyes", Body="Pair explanations followed by two contrasting solutions on the board helped us include quieter voices in under 10 minutes.", CreatedAt=DateTimeOffset.UtcNow.AddHours(-7) }] },
            new() { Id="t3", Title="Connecting local stories with reading lessons", Body="Our department is collecting local stories for reading practice. How do you get students involved in choosing and documenting them?", Region="Davao Region", Author="Liza Mendoza", Tags="literacy, mother-tongue, community" }
        };
        return new PlatformData { Profiles=profiles, Resources=resources, Topics=topics };
    }

    public static (List<Profile> Profiles, List<Resource> Resources, List<Topic> Topics, List<SeedAttachment> Attachments) ShowcaseEnrichment()
    {
        var profiles = new List<Profile>
        {
            new() { Id="p7", Name="Marisol Villanueva", School="Ilocos Norte National High School", Region="Ilocos Region", Subject="Filipino", Bio="Designing bilingual reading workshops and mother-tongue bridges for junior high learners.", IsSample=true },
            new() { Id="p8", Name="Dante Corpuz", School="Cagayan National High School", Region="Cagayan Valley", Subject="Araling Panlipunan", Bio="Bringing local history archives and structured civic debates into everyday social studies.", IsSample=true },
            new() { Id="p9", Name="Clarissa Dizon", School="Pampanga High School", Region="Central Luzon", Subject="Science", Bio="Action researcher focused on zero-lab physics demonstrations and low-print lab rubrics.", IsSample=true },
            new() { Id="p10", Name="Jerome Salcedo", School="Legazpi City Science High School", Region="Bicol Region", Subject="Mathematics", Bio="Developing visual fraction models and disaster-resilient continuity packets.", IsSample=true },
            new() { Id="p11", Name="Teresita Ocampo", School="Leyte National High School", Region="Eastern Visayas", Subject="English", Bio="Supporting struggling readers through structured peer reading pairs and phonics stations.", IsSample=true },
            new() { Id="p12", Name="Farhana Ampatuan", School="Cotabato City National High School", Region="BARMM", Subject="Values Education", Bio="Facilitating peace education, inclusive classroom circles, and community-anchored projects.", IsSample=true },
            new() { Id="p13", Name="Noel Bacalso", School="Cagayan de Oro National High School", Region="Northern Mindanao", Subject="ICT & Computer Science", Bio="Teaching computational thinking unplugged for schools with shared computer labs.", IsSample=true },
            new() { Id="p14", Name="Gemma Soriano", School="Puerto Princesa City National Science HS", Region="MIMAROPA", Subject="Science", Bio="Integrating coastal ecology and citizen-science field logs into Grade 9 biology.", IsSample=true }
        };

        var now = DateTimeOffset.UtcNow;
        var resources = new List<Resource>
        {
            new() { Id="r6", Title="Unplugged algorithms & logic cards (No-PC ICT)", Subject="ICT & Computer Science", Region="Northern Mindanao", Type="Lesson plan", Author="Noel Bacalso", GradeLevel="Grade 8", Language="English", Requirements="Offline, Low-print, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=81, CreatedAt=now.AddDays(-11), UpdatedAt=now.AddDays(-2), Summary="Four ready-to-print sorting and flowchart card games that teach core programming logic without needing a single working desktop computer." },
            new() { Id="r7", Title="Zero-lab physics: Forces & motion with bottle caps", Subject="Science", Region="Central Luzon", Type="Teaching resource", Author="Clarissa Dizon", GradeLevel="Grade 7", Language="English / Filipino", Requirements="Offline, Local materials, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=73, CreatedAt=now.AddDays(-9), UpdatedAt=now.AddDays(-1), Summary="Hands-on mechanics lab using recycled bottle caps, rubber bands, and string. Includes a 1-page printable rubric and quick formative exit tickets." },
            new() { Id="r8", Title="Structured peer-reading stations for Grade 4-6", Subject="English", Region="Eastern Visayas", Type="Guide", Author="Teresita Ocampo", GradeLevel="Grade 5", Language="English / Waray", Requirements="Offline, Low-print", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=61, CreatedAt=now.AddDays(-8), UpdatedAt=now.AddDays(-3), Summary="A 20-minute paired reading routine with partner role cards, fluency checklists, and simple decoding prompts for remediation periods." },
            new() { Id="r9", Title="Typhoon-ready 5-day home learning continuity pack", Subject="Mathematics", Region="Bicol Region", Type="Teaching resource", Author="Jerome Salcedo", GradeLevel="Grade 9", Language="English / Bikol", Requirements="Offline, Low-print", License="CC0", Status="Published", IsSample=true, DownloadCount=94, CreatedAt=now.AddDays(-6), UpdatedAt=now.AddHours(-14), Summary="Self-paced quadratic equations review designed for class suspensions: clear worked examples, self-check answer keys, and parent-friendly instructions." },
            new() { Id="r10", Title="Bilingual essay scaffolding: Filipino to English bridge", Subject="Filipino", Region="Ilocos Region", Type="Action research", Author="Marisol Villanueva", GradeLevel="Grade 10", Language="Filipino / English", Requirements="Offline, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=48, CreatedAt=now.AddDays(-5), UpdatedAt=now.AddDays(-4), Summary="Classroom findings and graphic organizers showing how drafting arguments first in Filipino/Ilocano improves structure and confidence in English essays." },
            new() { Id="r11", Title="Barangay oral history & civic debate toolkit", Subject="Araling Panlipunan", Region="Cagayan Valley", Type="Extension project", Author="Dante Corpuz", GradeLevel="Grade 11", Language="Filipino / English", Requirements="Offline, Local materials", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=33, CreatedAt=now.AddDays(-4), UpdatedAt=now.AddDays(-2), Summary="Interview ethics guide, question bank, and structured parliamentary debate rubric connecting local municipal history to national civics." },
            new() { Id="r12", Title="Inclusive classroom circle prompts for peace education", Subject="Values Education", Region="BARMM", Type="Guide", Author="Farhana Ampatuan", GradeLevel="Grade 8", Language="English / Filipino", Requirements="Offline, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=57, CreatedAt=now.AddDays(-3), UpdatedAt=now.AddHours(-9), Summary="Weekly 15-minute homeroom circle protocols that build empathy, restorative conflict resolution, and cross-cultural respect among diverse learners." }
        };

        var topics = new List<Topic>
        {
            new()
            {
                Id="t4", Title="Best low-print formative checks for 55-student sections?",
                Body="Printing weekly quizzes for 6 sections of 55 students quickly exhausts our paper budget. What quick, reliable formative assessment routines do you run on the board or in student notebooks?",
                Region="Central Luzon", Author="Clarissa Dizon", Tags="assessment, large-class, low-print",
                ResourceId="r7", CreatedAt=now.AddDays(-2), UpdatedAt=now.AddHours(-5), HelpfulReplyId="x4",
                Replies=
                [
                    new() { Id="x3", TopicId="t4", Author="Maria Santos", Body="We use 3-question 'exit corners' written on the last page of their math notebook. I scan only 10 notebooks per day on a rotating schedule so every learner gets feedback weekly.", CreatedAt=now.AddHours(-26) },
                    new() { Id="x4", TopicId="t4", Author="Noel Bacalso", Body="Four-corners / finger-voting (1 to 4) for one diagnostic multiple-choice question on the board takes 2 minutes and immediately shows which misconception needs re-teaching before dismissal.", CreatedAt=now.AddHours(-19) }
                ]
            },
            new()
            {
                Id="t5", Title="Keeping learning going during multi-day typhoon suspensions",
                Body="After consecutive weather suspensions, how are your departments pacing competencies without rushing learners who lost electricity or connectivity?",
                Region="Bicol Region", Author="Jerome Salcedo", Tags="continuity, pacing, offline",
                ResourceId="r9", CreatedAt=now.AddDays(-1), UpdatedAt=now.AddHours(-3),
                Replies=
                [
                    new() { Id="x5", TopicId="t5", Author="Teresita Ocampo", Body="We bundle two essential competencies into a 1-page worked-example sheet distributed at the start of every quarter as a 'rainy day packet' so students already have it at home.", CreatedAt=now.AddHours(-11) }
                ]
            },
            new()
            {
                Id="t6", Title="Running productive 45-minute LAC sessions teachers actually look forward to",
                Body="Our school wants to shift our monthly Learning Action Cell from compliance reporting to genuine classroom problem-solving. What formats have worked for your team?",
                Region="Western Visayas", Author="Ana Reyes", Tags="lac, peer-coaching, leadership",
                ResourceId="r5", CreatedAt=now.AddHours(-30), UpdatedAt=now.AddHours(-4), HelpfulReplyId="x6",
                Replies=
                [
                    new() { Id="x6", TopicId="t6", Author="Farhana Ampatuan", Body="We use a '15-15-15' structure: 15 minutes for one teacher to share a real lesson snag, 15 minutes of peer brainstorming using student work samples, and 15 minutes to co-draft one concrete tweak to try next week.", CreatedAt=now.AddHours(-16) }
                ]
            }
        };

        var attachments = new List<SeedAttachment>
        {
            new("r2", "number-talks-routine-grade6.txt", """
                GUROUP CLASSROOM RESOURCE — NUMBER TALKS FOR MIXED-ABILITY CLASSES (GRADE 6)
                Author: Maria Santos · Rizal National High School (NCR) · License: CC BY 4.0
                Classroom Requirements: Offline, Large class (45+ learners), Low-print

                1. PURPOSE (12 MINUTES DAILY)
                Build mental computation flexibility and give quieter learners a structured, low-stakes
                way to explain mathematical reasoning before whole-class discussion.

                2. STEP-BY-STEP ROUTINE
                - Minute 0-2 (Silent Think Time): Write one problem on the board (e.g., 18 x 5).
                  Students keep hands down and hold a quiet thumb against their chest when ready.
                - Minute 2-5 (Turn & Explain): Pair with seatmate. Partner A explains their strategy;
                  Partner B repeats it back in their own words before sharing theirs.
                - Minute 5-10 (Two Contrasting Strategies): Invite two students who solved it differently
                  (e.g., 10x5 + 8x5 vs. 20x5 - 2x5) to share while you scribe accurately on the board.
                - Minute 10-12 (Reflection): Ask the class: "Which strategy feels fastest for 19 x 5?"

                3. QUICK DIFFERENTIATION PROMPTS
                - Support: "Can you break one number into tens and ones?"
                - Extension: "Can you find a second strategy that uses subtraction or halving?"
                """),
            new("r6", "unplugged-algorithms-cards-grade8.txt", """
                GUROUP CLASSROOM RESOURCE — UNPLUGGED ALGORITHMS & LOGIC CARDS (GRADE 8 ICT)
                Author: Noel Bacalso · Cagayan de Oro National High School (Northern Mindanao) · CC BY 4.0
                Classroom Requirements: Offline, Low-print, Large class

                ACTIVITY 1: HUMAN BUBBLE SORT (15 MINUTES)
                - Materials: 6 index cards or folded paper slips numbered 12, 4, 19, 7, 15, 2.
                - Setup: 6 volunteers stand in front holding one card each. The class acts as the CPU.
                - Rule: Compare two adjacent learners. If the left number is larger, swap positions.
                - Debrief: Count total comparisons vs. swaps. Ask how many passes guarantee a sorted line.

                ACTIVITY 2: FLOWCHART TREASURE PATH (20 MINUTES)
                - Groups write a 6-step IF/ELSE instruction set to guide a blindfolded classmate from
                  the door to the chalkboard avoiding two chairs.
                - Key Concept: Edge cases, loops, and debugging ambiguous instructions.
                """),
            new("r7", "zero-lab-physics-forces-grade7.txt", """
                GUROUP CLASSROOM RESOURCE — ZERO-LAB PHYSICS: FORCES & MOTION (GRADE 7)
                Author: Clarissa Dizon · Pampanga High School (Central Luzon) · CC BY 4.0
                Classroom Requirements: Offline, Local materials, Large class

                MATERIALS PER GROUP OF 5:
                - 3 plastic bottle caps, 1 rubber band, 1 ruler, masking tape, 1 notebook.

                INVESTIGATION STEPS:
                1. Tape a starting line on the desk. Stretch the rubber band 2 cm, 4 cm, and 6 cm
                   to launch a bottle cap. Measure stopping distance across 3 trials each.
                2. Repeat with two bottle caps stacked together (doubled mass).
                3. Record mean distance in notebooks and sketch a stretch-vs-distance bar graph.

                EXIT TICKET (WRITE IN NOTEBOOK):
                "When we doubled the mass using the same rubber band stretch, what happened to the
                distance traveled, and which law of motion explains it?"
                """),
            new("r9", "typhoon-continuity-pack-grade9-math.txt", """
                GUROUP CLASSROOM RESOURCE — 5-DAY HOME LEARNING CONTINUITY PACK (GRADE 9 MATH)
                Author: Jerome Salcedo · Legazpi City Science High School (Bicol Region) · License: CC0
                Classroom Requirements: Offline, Low-print

                DESIGNED FOR WEATHER SUSPENSIONS (SELF-PACED, NO INTERNET REQUIRED)
                - Day 1: Identifying a, b, c in Standard Form (ax^2 + bx + c = 0) + 5 practice items.
                - Day 2: Solving by Extracting Square Roots (worked example + self-check key).
                - Day 3: Solving by Factoring (zero-product property + error-spotting box).
                - Day 4: Checking solutions by substitution (real-world garden area problem).
                - Day 5: 3-item Confidence Check ("Ready / Need Review / Ask Teacher").

                NOTE FOR PARENTS & GUARDIANS:
                Learners only need 25 minutes per day and a pencil. Answer keys are folded at the
                bottom of Page 2 so students can check their own understanding immediately.
                """)
        };

        return (profiles, resources, topics, attachments);
    }
}
