using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace StarLink;

public sealed record SeedAttachment(string ResourceId, string FileName, string Content, string Format = "TXT", string? Subtitle = null);
public sealed record SeedPeerAccount(string Email, Profile Profile);
public sealed record SeedReplyAddition(string Id, string TopicId, string Author, string Body, int HoursAgo);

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
            new() { Id="r1", Title="Low-cost water quality investigation", Subject="Science", Region="CALABARZON", Type="Action research", Author="Alex Rivera", GradeLevel="Grade 8", Language="English", Requirements="Offline, Local materials", License="CC BY 4.0", DownloadCount=112, Summary="A classroom-ready investigation using locally available materials to explore water quality, turbidity, pH indicators, and evidence collection." },
            new() { Id="r2", Title="Number talks for mixed-ability classes", Subject="Mathematics", Region="NCR", Type="Lesson plan", Author="Maria Santos", GradeLevel="Grade 6", Language="English / Filipino", Requirements="Offline, Large class, Low-print", License="CC BY 4.0", DownloadCount=146, Summary="A 12-minute daily mental math routine that invites quieter learners to explain different ways of solving the same problem in 45+ student classrooms." },
            new() { Id="r3", Title="Community stories as reading material", Subject="English", Region="Davao Region", Type="Teaching resource", Author="Liza Mendoza", GradeLevel="Grade 5", Language="English / Cebuano", Requirements="Offline, Local materials, Low-print", License="CC BY-SA 4.0", DownloadCount=89, Summary="A step-by-step guide for building comprehension and fluency lessons from family stories and oral histories in the local barangay." },
            new() { Id="r4", Title="School garden data notebook", Subject="Science", Region="Central Visayas", Type="Extension project", Author="Jose Dela Cruz", GradeLevel="Grade 7", Language="English", Requirements="Offline, Local materials", License="CC BY 4.0", DownloadCount=84, Summary="Student observation sheets for tracking Gulayan sa Paaralan plant growth, graphing trends, and presenting findings to the school community." },
            new() { Id="r5", Title="Peer coaching circle starter kit", Subject="Professional learning", Region="Western Visayas", Type="Guide", Author="Ana Reyes", GradeLevel="All grades", Language="English / Filipino", Requirements="Offline, Low-print", License="CC0", DownloadCount=129, Summary="Facilitation prompts, observation norms, and a 45-minute agenda for a teacher-led monthly LAC (Learning Action Cell) practice-sharing circle." }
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
            new() { Id="r6", Title="Unplugged algorithms & logic cards (No-PC ICT)", Subject="ICT & Computer Science", Region="Northern Mindanao", Type="Lesson plan", Author="Noel Bacalso", GradeLevel="Grade 8", Language="English", Requirements="Offline, Low-print, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=134, CreatedAt=now.AddDays(-11), UpdatedAt=now.AddDays(-2), Summary="Four ready-to-print sorting and flowchart card games that teach core programming logic without needing a single working desktop computer." },
            new() { Id="r7", Title="Zero-lab physics: Forces & motion with bottle caps", Subject="Science", Region="Central Luzon", Type="Teaching resource", Author="Clarissa Dizon", GradeLevel="Grade 7", Language="English / Filipino", Requirements="Offline, Local materials, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=124, CreatedAt=now.AddDays(-9), UpdatedAt=now.AddHours(-8), Summary="Hands-on mechanics lab using recycled bottle caps, rubber bands, and string. Includes a 1-page printable rubric and quick formative exit tickets." },
            new() { Id="r8", Title="Structured peer-reading stations for Grade 4-6", Subject="English", Region="Eastern Visayas", Type="Guide", Author="Teresita Ocampo", GradeLevel="Grade 5", Language="English / Waray", Requirements="Offline, Low-print", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=98, CreatedAt=now.AddDays(-8), UpdatedAt=now.AddDays(-3), Summary="A 20-minute paired reading routine with partner role cards, fluency checklists, and simple decoding prompts for remediation periods." },
            new() { Id="r9", Title="Typhoon-ready 5-day home learning continuity pack", Subject="Mathematics", Region="Bicol Region", Type="Teaching resource", Author="Jerome Salcedo", GradeLevel="Grade 9", Language="English / Bikol", Requirements="Offline, Low-print", License="CC0", Status="Published", IsSample=true, DownloadCount=158, CreatedAt=now.AddDays(-6), UpdatedAt=now.AddHours(-14), Summary="Self-paced quadratic equations review designed for class suspensions: clear worked examples, self-check answer keys, and parent-friendly instructions." },
            new() { Id="r10", Title="Bilingual essay scaffolding: Filipino to English bridge", Subject="Filipino", Region="Ilocos Region", Type="Action research", Author="Marisol Villanueva", GradeLevel="Grade 10", Language="Filipino / English", Requirements="Offline, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=86, CreatedAt=now.AddDays(-5), UpdatedAt=now.AddDays(-4), Summary="Classroom findings and graphic organizers showing how drafting arguments first in Filipino/Ilocano improves structure and confidence in English essays." },
            new() { Id="r11", Title="Barangay oral history & civic debate toolkit", Subject="Araling Panlipunan", Region="Cagayan Valley", Type="Extension project", Author="Dante Corpuz", GradeLevel="Grade 11", Language="Filipino / English", Requirements="Offline, Local materials", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=71, CreatedAt=now.AddDays(-4), UpdatedAt=now.AddDays(-2), Summary="Interview ethics guide, question bank, and structured parliamentary debate rubric connecting local municipal history to national civics." },
            new() { Id="r12", Title="Inclusive classroom circle prompts for peace education", Subject="Values Education", Region="BARMM", Type="Guide", Author="Farhana Ampatuan", GradeLevel="Grade 8", Language="English / Filipino", Requirements="Offline, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=105, CreatedAt=now.AddDays(-3), UpdatedAt=now.AddHours(-9), Summary="Weekly 15-minute homeroom circle protocols that build empathy, restorative conflict resolution, and cross-cultural respect among diverse learners." }
        };

        var topics = new List<Topic>
        {
            new()
            {
                Id="t4", Title="Best low-print formative checks for 55-student sections?",
                Body="Printing weekly quizzes for 6 sections of 55 students quickly exhausts our paper budget. What quick, reliable formative assessment routines do you run on the board or in student notebooks?",
                Region="Central Luzon", Author="Clarissa Dizon", Tags="assessment, large-class, low-print",
                ResourceId="r7", CreatedAt=now.AddHours(-4), UpdatedAt=now.AddHours(-2), HelpfulReplyId="x4",
                Replies=
                [
                    new() { Id="x3", TopicId="t4", Author="Maria Santos", Body="We use 3-question 'exit corners' written on the last page of their math notebook. I scan only 10 notebooks per day on a rotating schedule so every learner gets feedback weekly.", CreatedAt=now.AddHours(-3) },
                    new() { Id="x4", TopicId="t4", Author="Noel Bacalso", Body="Four-corners / finger-voting (1 to 4) for one diagnostic multiple-choice question on the board takes 2 minutes and immediately shows which misconception needs re-teaching before dismissal.", CreatedAt=now.AddHours(-2) }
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

    public static (
        List<Profile> SampleProfiles,
        List<SeedPeerAccount> PeerAccounts,
        List<Resource> Resources,
        List<Topic> Topics,
        List<SeedReplyAddition> ExtraReplies,
        List<SeedAttachment> Attachments,
        Dictionary<string, int> EndorsementTargets,
        Dictionary<string, int> TopicVoteTargets
    ) ShowcaseEnrichmentV3()
    {
        var now = DateTimeOffset.UtcNow;

        // Additional labeled demonstration profiles — including Central Luzon sample educators & full 17-region coverage.
        var sampleProfiles = new List<Profile>
        {
            new() { Id="p15", Name="Renato Pangilinan", School="Marcelo H. del Pilar National High School", Region="Central Luzon", Subject="Science", Bio="Earth and physical science teacher building improvised weather instruments and flood-readiness investigations in Bulacan.", IsSample=true },
            new() { Id="p16", Name="Mayumi Guevarra", School="Tarlac National High School", Region="Central Luzon", Subject="Araling Panlipunan", Bio="Facilitating primary-source document circles and local agricultural history projects for large junior high classes.", IsSample=true },
            new() { Id="p17", Name="Arnel Montemayor", School="Zamboanga City High School (Main)", Region="Zamboanga Peninsula", Subject="Science", Bio="Designing coastal mangrove biodiversity transects and bilingual Chavacano-English lab guides.", IsSample=true },
            new() { Id="p18", Name="Rowena Tupas", School="General Santos City National High School", Region="SOCCSKSARGEN", Subject="Mathematics", Bio="Contextualizing statistics and linear functions using local fisheries and market supply data.", IsSample=true },
            new() { Id="p19", Name="Melchor Baldoza", School="Agusan National High School", Region="Caraga", Subject="English", Bio="Guiding senior high school research writing, community journalism, and oral presentation clinics.", IsSample=true },
            new() { Id="p20", Name="Rosario Catacutan", School="Quezon Science High School", Region="CALABARZON", Subject="Mathematics", Bio="Creating low-print geometric proof cards and collaborative board-work protocols for Grade 8-10.", IsSample=true },
            new() { Id="p21", Name="Bayani Lumacad", School="Tagum City National High School", Region="Davao Region", Subject="Technology and Livelihood Education", Bio="Integrating school electrical safety audits and solar lantern assembly into TLE exploratory modules.", IsSample=true },
            new() { Id="p22", Name="Lourdes Magbanua", School="Negros Occidental High School", Region="Western Visayas", Subject="Filipino", Bio="Developing Hiligaynon-Filipino comparative poetry modules and rubric-guided spoken word performance.", IsSample=true }
        };

        // Registered peer educator accounts across regions (real Identity accounts + verified educator profiles).
        var peerAccounts = new List<SeedPeerAccount>
        {
            new("camille.soriano@teachers.guroup.example", new Profile { Name="Camille Soriano", School="Quezon City Science High School", Region="NCR", Subject="Science", Bio="Chemistry teacher adapting microscale experiments using household indicators and droppers." }),
            new("paolo.evangelista@teachers.guroup.example", new Profile { Name="Paolo Evangelista", School="Manila Science High School", Region="NCR", Subject="ICT & Computer Science", Bio="Coaching data literacy, spreadsheet modeling, and paper-prototyping for senior high learners." }),
            new("grace.manalo@teachers.guroup.example", new Profile { Name="Grace Manalo", School="Pasig City Science High School", Region="NCR", Subject="English", Bio="Scaffolding academic reading synthesis and peer-review checklists for 50-learner sections." }),
            new("benjamin.tolentino@teachers.guroup.example", new Profile { Name="Benjamin Tolentino", School="Cavite National High School", Region="CALABARZON", Subject="Araling Panlipunan", Bio="Using barangay disaster maps and municipal ordinances to teach civic participation." }),
            new("irene.velasco@teachers.guroup.example", new Profile { Name="Irene Velasco", School="Batangas National High School", Region="CALABARZON", Subject="Filipino", Bio="Mentoring student campus journalists and crafting quick reading comprehension diagnostics." }),
            new("rafael.aquino@teachers.guroup.example", new Profile { Name="Rafael Aquino", School="Dagupan City National High School", Region="Ilocos Region", Subject="Mathematics", Bio="Sharing visual ratio-and-proportion foldables and weekly spiral review warmups." }),
            new("ester.banganan@teachers.guroup.example", new Profile { Name="Ester Banganan", School="Mountain Province General Comprehensive HS", Region="Cordillera Administrative Region", Subject="Science", Bio="Connecting terrace hydrology, soil conservation, and indigenous ecological knowledge with Grade 7 Earth Science." }),
            new("samuel.adduru@teachers.guroup.example", new Profile { Name="Samuel Adduru", School="Isabela National High School", Region="Cagayan Valley", Subject="Mathematics", Bio="Building agricultural yield estimation tasks for senior high General Mathematics." }),
            new("divina.imperial@teachers.guroup.example", new Profile { Name="Divina Imperial", School="Camarines Sur National High School", Region="Bicol Region", Subject="Science", Bio="Designing volcanic hazard preparedness simulations and ashfall water-filtration labs." }),
            new("miguel.villamor@teachers.guroup.example", new Profile { Name="Miguel Villamor", School="Mandaue City Comprehensive National HS", Region="Central Visayas", Subject="MAPEH", Bio="Leading inclusive movement routines, folk rhythm ensembles, and peer wellness check-ins." }),
            new("corazon.abellanosa@teachers.guroup.example", new Profile { Name="Corazon Abellanosa", School="Dumaguete Science High School", Region="Central Visayas", Subject="English", Bio="Teaching structured argumentative writing through 15-minute evidence cards." }),
            new("hernan.delgado@teachers.guroup.example", new Profile { Name="Hernan Delgado", School="Capiz National High School", Region="Western Visayas", Subject="Science", Bio="Exploring estuarine biology and low-cost microscope slide preparation using clear tape." }),
            new("milagros.abad@teachers.guroup.example", new Profile { Name="Milagros Abad", School="Tacloban City National High School", Region="Eastern Visayas", Subject="Values Education", Bio="Facilitating trauma-informed homeroom routines and community resilience journals." }),
            new("amirah.macarambon@teachers.guroup.example", new Profile { Name="Amirah Macarambon", School="Marawi City National High School", Region="BARMM", Subject="Mathematics", Bio="Connecting geometric tessellations with traditional okir patterns and collaborative board proofs." }),
            new("reynaldo.quijano@teachers.guroup.example", new Profile { Name="Reynaldo Quijano", School="Misamis Oriental General Comprehensive HS", Region="Northern Mindanao", Subject="Araling Panlipunan", Bio="Teaching contemporary economic issues using local cooperative case studies." }),
            new("shiela.cabrera@teachers.guroup.example", new Profile { Name="Shiela Cabrera", School="Bukidnon National High School", Region="Northern Mindanao", Subject="English", Bio="Running 10-minute vocabulary routines and mother-tongue comprehension bridges for Grade 7." }),
            new("rodrigo.tamayo@teachers.guroup.example", new Profile { Name="Rodrigo Tamayo", School="Koronadal National Comprehensive High School", Region="SOCCSKSARGEN", Subject="Science", Bio="Developing zero-electricity optics demonstrations using mirrors, laser pointers, and chalk dust." }),
            new("celia.magsaysay@teachers.guroup.example", new Profile { Name="Celia Magsaysay", School="Oriental Mindoro National High School", Region="MIMAROPA", Subject="Professional learning", Bio="Coordinating school-based Learning Action Cells on formative assessment and lesson study." })
        };

        var resources = new List<Resource>
        {
            // Central Luzon additional resources (so Science + Central Luzon narrows to 3 items, and adding "bottle caps" narrows to 1!)
            new() { Id="r13", Title="Improvised monsoon rain-gauge & barangay flood log", Subject="Science", Region="Central Luzon", Type="Extension project", Author="Renato Pangilinan", GradeLevel="Grade 8", Language="English / Filipino", Requirements="Offline, Local materials, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=97, CreatedAt=now.AddDays(-12), UpdatedAt=now.AddDays(-2), Summary="Students build calibrated rain gauges from 1.5L clear containers, track daily rainfall during habagat weeks, and correlate readings with barangay drainage advisories." },
            new() { Id="r14", Title="Cardboard fault-block & seismic wave table", Subject="Science", Region="Central Luzon", Type="Teaching resource", Author="Clarissa Dizon", GradeLevel="Grade 10", Language="English / Filipino", Requirements="Offline, Local materials", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=88, CreatedAt=now.AddDays(-14), UpdatedAt=now.AddDays(-4), Summary="Cut-and-fold corrugated cardboard models illustrating normal, reverse, and strike-slip faults alongside PHIVOLCS intensity scale cards." },
            new() { Id="r15", Title="Central Luzon rice-granary primary source stations", Subject="Araling Panlipunan", Region="Central Luzon", Type="Lesson plan", Author="Mayumi Guevarra", GradeLevel="Grade 9", Language="Filipino / English", Requirements="Offline, Low-print, Large class", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=64, CreatedAt=now.AddDays(-15), UpdatedAt=now.AddDays(-5), Summary="Four rotating table stations using municipal harvest ledgers, farmer interviews, and irrigation maps to teach supply, demand, and agrarian reform." },

            // NCR
            new() { Id="r16", Title="Microscale acid-base titration with purple cabbage drops", Subject="Science", Region="NCR", Type="Lesson plan", Author="Camille Soriano", GradeLevel="Grade 9", Language="English", Requirements="Offline, Local materials, Large class", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=164, CreatedAt=now.AddDays(-10), UpdatedAt=now.AddHours(-11), Summary="Run safe, zero-glassware pH investigations on laminated plastic sheets using calamansi, baking soda, soap water, and red cabbage extract." },
            new() { Id="r17", Title="Paper spreadsheet & data-cleaning simulation (No-Lab SHS)", Subject="ICT & Computer Science", Region="NCR", Type="Teaching resource", Author="Paolo Evangelista", GradeLevel="Grade 11", Language="English", Requirements="Offline, Low-print, Large class", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=119, CreatedAt=now.AddDays(-13), UpdatedAt=now.AddDays(-1), Summary="Teaches VLOOKUP logic, conditional aggregation, and dirty-data spotting on a 1-page barangay census table before students touch shared lab PCs." },
            new() { Id="r18", Title="Peer-review synthesis matrix for 50-student research classes", Subject="English", Region="NCR", Type="Guide", Author="Grace Manalo", GradeLevel="Grade 12", Language="English", Requirements="Offline, Low-print, Large class", License="CC BY-SA 4.0", Status="Published", IsSample=false, DownloadCount=131, CreatedAt=now.AddDays(-9), UpdatedAt=now.AddDays(-2), Summary="Structured 3-column literature synthesis grid and 15-minute triad peer-critique protocol that cuts teacher marking load in Practical Research 2." },

            // CALABARZON
            new() { Id="r19", Title="Barangay hazard mapping & DRRM civic action brief", Subject="Araling Panlipunan", Region="CALABARZON", Type="Extension project", Author="Benjamin Tolentino", GradeLevel="Grade 10", Language="Filipino / English", Requirements="Offline, Local materials", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=92, CreatedAt=now.AddDays(-16), UpdatedAt=now.AddDays(-3), Summary="Field walk rubric and municipal risk-matrix template connecting contemporary environmental issues to local Sangguniang Kabataan proposals." },
            new() { Id="r20", Title="10-minute Filipino reading comprehension diagnostic strips", Subject="Filipino", Region="CALABARZON", Type="Teaching resource", Author="Irene Velasco", GradeLevel="Grade 7", Language="Filipino", Requirements="Offline, Low-print, Large class", License="CC0", Status="Published", IsSample=false, DownloadCount=141, CreatedAt=now.AddDays(-7), UpdatedAt=now.AddHours(-19), Summary="Reusable half-sheet informational passages with literal, inferential, and critical thinking prompts aligned with Phil-IRI screening goals." },
            new() { Id="r21", Title="Collaborative board-proof cards for triangle congruence", Subject="Mathematics", Region="CALABARZON", Type="Lesson plan", Author="Rosario Catacutan", GradeLevel="Grade 8", Language="English", Requirements="Offline, Low-print, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=108, CreatedAt=now.AddDays(-18), UpdatedAt=now.AddDays(-6), Summary="Scrambled two-column geometric proof strips that teams sequence on chalkboards before defending each postulate aloud." },

            // Cordillera, Ilocos, Cagayan Valley
            new() { Id="r22", Title="Rice-terrace watershed & soil erosion tray inquiry", Subject="Science", Region="Cordillera Administrative Region", Type="Action research", Author="Ester Banganan", GradeLevel="Grade 7", Language="English / Filipino", Requirements="Offline, Local materials", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=95, CreatedAt=now.AddDays(-11), UpdatedAt=now.AddDays(-3), Summary="Comparative runoff experiment showing how contoured terraces and vegetative cover reduce sediment loss compared to bare slopes." },
            new() { Id="r23", Title="Home electrical load audit & safety costing sheet", Subject="Technology and Livelihood Education", Region="Cordillera Administrative Region", Type="Teaching resource", Author="Ramon Flores", GradeLevel="Grade 9", Language="English / Filipino", Requirements="Offline, Low-print", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=79, CreatedAt=now.AddDays(-19), UpdatedAt=now.AddDays(-7), Summary="Practical TLE worksheet guiding learners to compute household kilowatt-hour consumption from appliance wattages and electric meter readings." },
            new() { Id="r24", Title="Visual ratio foldables & market unit-price sprint", Subject="Mathematics", Region="Ilocos Region", Type="Lesson plan", Author="Rafael Aquino", GradeLevel="Grade 6", Language="English / Ilocano", Requirements="Offline, Low-print, Large class", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=87, CreatedAt=now.AddDays(-12), UpdatedAt=now.AddDays(-4), Summary="Tape-diagram foldables using public market produce bundles to build proportional reasoning without calculators." },
            new() { Id="r25", Title="Corn & palay harvest break-even modeling in General Math", Subject="Mathematics", Region="Cagayan Valley", Type="Teaching resource", Author="Samuel Adduru", GradeLevel="Grade 11", Language="English / Filipino", Requirements="Offline, Low-print", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=74, CreatedAt=now.AddDays(-14), UpdatedAt=now.AddDays(-5), Summary="Piecewise and linear function problem sets grounded in real Cagayan Valley seed, fertilizer, drying, and farmgate pricing." },

            // MIMAROPA & Bicol
            new() { Id="r26", Title="Intertidal seagrass & mangrove field-quadrat guide", Subject="Science", Region="MIMAROPA", Type="Extension project", Author="Gemma Soriano", GradeLevel="Grade 9", Language="English / Filipino", Requirements="Offline, Local materials", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=76, CreatedAt=now.AddDays(-15), UpdatedAt=now.AddDays(-4), Summary="String-and-bamboo 1m quadrat protocol for estimating coastal species diversity and plastic debris density without lab sensors." },
            new() { Id="r27", Title="Lesson-study observation & student-thinking tracker", Subject="Professional learning", Region="MIMAROPA", Type="Guide", Author="Celia Magsaysay", GradeLevel="All grades", Language="English / Filipino", Requirements="Offline, Low-print", License="CC0", Status="Published", IsSample=false, DownloadCount=103, CreatedAt=now.AddDays(-8), UpdatedAt=now.AddDays(-1), Summary="Shifts peer classroom visits away from grading the teacher toward documenting how three focal students respond to key lesson tasks." },
            new() { Id="r28", Title="Volcanic ashfall preparedness & multi-layer water filter lab", Subject="Science", Region="Bicol Region", Type="Lesson plan", Author="Divina Imperial", GradeLevel="Grade 9", Language="English / Bikol", Requirements="Offline, Local materials, Large class", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=127, CreatedAt=now.AddDays(-10), UpdatedAt=now.AddHours(-22), Summary="Integrates PHIVOLCS Mayon alert bulletins with an inquiry lab testing gravel, sand, charcoal, and cloth filtration turbidity." },

            // Western, Central, Eastern Visayas
            new() { Id="r29", Title="Clear-tape & water-drop lens microscopy for plant stomata", Subject="Science", Region="Western Visayas", Type="Teaching resource", Author="Hernan Delgado", GradeLevel="Grade 8", Language="English / Hiligaynon", Requirements="Offline, Local materials", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=115, CreatedAt=now.AddDays(-9), UpdatedAt=now.AddDays(-2), Summary="Nail-varnish or clear-packing-tape leaf impression technique paired with single-microscope projection tips for 50-learner biology classes." },
            new() { Id="r30", Title="Comparative Hiligaynon-Filipino spoken poetry workshop", Subject="Filipino", Region="Western Visayas", Type="Lesson plan", Author="Lourdes Magbanua", GradeLevel="Grade 9", Language="Filipino", Requirements="Offline, Large class", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=68, CreatedAt=now.AddDays(-17), UpdatedAt=now.AddDays(-6), Summary="Three-day performance poetry sequence highlighting imagery, regional voice, and peer rubric scoring." },
            new() { Id="r31", Title="Bamboo & desk percussion rhythm ensemble for MAPEH", Subject="MAPEH", Region="Central Visayas", Type="Lesson plan", Author="Miguel Villamor", GradeLevel="Grade 7", Language="English / Cebuano", Requirements="Offline, Local materials, Large class", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=91, CreatedAt=now.AddDays(-11), UpdatedAt=now.AddDays(-3), Summary="Polyrhythmic Visayan folk accompaniment patterns taught through body percussion and recycled bamboo stamping tubes." },
            new() { Id="r32", Title="15-minute claim-evidence-reasoning (CER) debate cards", Subject="English", Region="Central Visayas", Type="Teaching resource", Author="Corazon Abellanosa", GradeLevel="Grade 10", Language="English", Requirements="Offline, Low-print, Large class", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=122, CreatedAt=now.AddDays(-7), UpdatedAt=now.AddHours(-17), Summary="Sentence-starter prompt cards and rapid counter-argument rounds that get every row speaking during persuasive writing units." },
            new() { Id="r33", Title="Post-storm wellness check-in & resilience journal prompts", Subject="Values Education", Region="Eastern Visayas", Type="Guide", Author="Milagros Abad", GradeLevel="All grades", Language="English / Waray", Requirements="Offline, Low-print, Large class", License="CC0", Status="Published", IsSample=false, DownloadCount=109, CreatedAt=now.AddDays(-6), UpdatedAt=now.AddHours(-15), Summary="Psychological First Aid-aligned homeroom openers helping learners name stressors, rebuild routines, and support peers after typhoons." },

            // Mindanao regions: Zamboanga, Northern Mindanao, Davao, SOCCSKSARGEN, Caraga, BARMM
            new() { Id="r34", Title="Bilingual Chavacano-English coastal food-web cards", Subject="Science", Region="Zamboanga Peninsula", Type="Teaching resource", Author="Arnel Montemayor", GradeLevel="Grade 7", Language="English / Chavacano", Requirements="Offline, Local materials, Low-print", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=63, CreatedAt=now.AddDays(-13), UpdatedAt=now.AddDays(-4), Summary="24 species role cards featuring Zamboanga marine life to model trophic energy transfer and overfishing cascades." },
            new() { Id="r35", Title="Cooperative enterprise case study: Bukidnon & Misamis farmers", Subject="Araling Panlipunan", Region="Northern Mindanao", Type="Action research", Author="Reynaldo Quijano", GradeLevel="Grade 9", Language="Filipino / English", Requirements="Offline, Low-print", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=77, CreatedAt=now.AddDays(-12), UpdatedAt=now.AddDays(-3), Summary="Classroom simulation showing how agricultural cooperatives pool transport costs, stabilize prices, and build rural credit." },
            new() { Id="r36", Title="Solar bottle bulb & basic DC circuit troubleshooting kit", Subject="Technology and Livelihood Education", Region="Davao Region", Type="Extension project", Author="Bayani Lumacad", GradeLevel="Grade 8", Language="English / Cebuano", Requirements="Offline, Local materials", License="CC BY-SA 4.0", Status="Published", IsSample=true, DownloadCount=85, CreatedAt=now.AddDays(-14), UpdatedAt=now.AddDays(-5), Summary="Hands-on TLE module pairing daytime refraction skylight demos with 9V battery series-parallel fault diagnosis." },
            new() { Id="r37", Title="Zero-electricity ray optics with pocket mirrors & chalk dust", Subject="Science", Region="SOCCSKSARGEN", Type="Lesson plan", Author="Rodrigo Tamayo", GradeLevel="Grade 10", Language="English", Requirements="Offline, Local materials, Large class", License="CC BY 4.0", Status="Published", IsSample=false, DownloadCount=114, CreatedAt=now.AddDays(-8), UpdatedAt=now.AddHours(-20), Summary="Demonstrate reflection, refraction in water bottles, and focal length clearly in bright classrooms during power interruptions." },
            new() { Id="r38", Title="Fisheries catch statistics & quartile graphing dataset", Subject="Mathematics", Region="SOCCSKSARGEN", Type="Teaching resource", Author="Rowena Tupas", GradeLevel="Grade 10", Language="English / Filipino", Requirements="Offline, Low-print", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=72, CreatedAt=now.AddDays(-15), UpdatedAt=now.AddDays(-4), Summary="Authentic monthly tuna-landing figures from General Santos ports for computing deciles, quartiles, and box-and-whisker plots." },
            new() { Id="r39", Title="Oral research defense rubric & 3-minute pitch clinic", Subject="English", Region="Caraga", Type="Guide", Author="Melchor Baldoza", GradeLevel="Grade 12", Language="English", Requirements="Offline, Low-print, Large class", License="CC BY 4.0", Status="Published", IsSample=true, DownloadCount=93, CreatedAt=now.AddDays(-11), UpdatedAt=now.AddDays(-2), Summary="Streamlines senior high Practical Research defenses when 10+ groups must present and receive actionable panel feedback in two class periods." },
            new() { Id="r40", Title="Okir geometric symmetry & transformational tessellations", Subject="Mathematics", Region="BARMM", Type="Lesson plan", Author="Amirah Macarambon", GradeLevel="Grade 7", Language="English / Maranao", Requirements="Offline, Local materials, Low-print", License="CC BY-SA 4.0", Status="Published", IsSample=false, DownloadCount=117, CreatedAt=now.AddDays(-7), UpdatedAt=now.AddHours(-12), Summary="Explores translation, reflection, and rotational symmetry through traditional Maranao and Maguindanaon geometric motifs on grid paper." }
        };

        var extraReplies = new List<SeedReplyAddition>
        {
            new("x1b", "t1", "Camille Soriano", "Laminated 1-page station cards taped to four corners of the room saved us! Groups copy only the data table into their notebooks and rotate every 8 minutes.", 14),
            new("x1c", "t1", "Rodrigo Tamayo", "Assigning a 'materials manager' per row to collect reusable trays at the 5-minute warning bell keeps back-to-back sections running on time.", 9),
            new("x2b", "t2", "Rafael Aquino", "Silent hand signals work wonders in 50+ sections: closed fist on chest while thinking, one finger for one strategy, two fingers if they found a backup method.", 6),
            new("x2c", "t2", "Amirah Macarambon", "I keep a simple seating-grid clipboard and tick 8 names per day so quieter back-row students get invited first during pair-share debriefs.", 4),
            new("x3a", "t3", "Melchor Baldoza", "We send home a 3-question 'Kusina Interview' slip where learners ask an elder about how their street or barangay got its name, then translate key phrases together in class.", 22),
            new("x3b", "t3", "Marisol Villanueva", "Having students illustrate a 4-panel storyboard first lowers anxiety before they write the English or Filipino summary paragraph.", 15),
            new("x5b", "t5", "Divina Imperial", "We also agree as a grade-level team to trim overlapping trivia items and protect 15 minutes upon return strictly for emotional check-in and error clinic.", 8),
            new("x5c", "t5", "Milagros Abad", "Text-message study buddies (grouped by purok/sitio) helped learners who had no mobile data borrow the 1-page printed packet from a neighbor.", 5),
            new("x6b", "t6", "Celia Magsaysay", "Rotating facilitation among regular classroom teachers rather than always having department heads lead made everyone way more candid about what flopped in class.", 12),
            new("x6c", "t6", "Grace Manalo", "Ending every LAC with just ONE shared artifact uploaded to our folder prevents the 'great talk, zero follow-through' trap.", 7)
        };

        var topics = new List<Topic>
        {
            // Central Luzon additional discussions (so Regional Atlas -> Central Luzon -> Discussions shows 3 rich discussions!)
            new()
            {
                Id="t7", Title="Calibrating improvised rain gauges across multiple sections",
                Body="For teachers running outdoor weather logs during habagat season, how do you prevent evaporation or stray tampering between morning and afternoon Grade 8 shifts?",
                Region="Central Luzon", Author="Renato Pangilinan", Tags="science, weather, local-materials",
                ResourceId="r13", CreatedAt=now.AddHours(-28), UpdatedAt=now.AddHours(-9), HelpfulReplyId="x7b",
                Replies=
                [
                    new() { Id="x7a", TopicId="t7", Author="Ester Banganan", Body="Adding three drops of cooking oil inside the collector bottle forms a thin surface film that virtually stops afternoon evaporation without affecting millimeter readings.", CreatedAt=now.AddHours(-21) },
                    new() { Id="x7b", TopicId="t7", Author="Divina Imperial", Body="We mount three gauges beside the flagpole security post and assign PM-shift monitors to verify AM readings before emptying — turning cross-shift checking into a precision lesson!", CreatedAt=now.AddHours(-15) },
                    new() { Id="x7c", TopicId="t7", Author="Renato Pangilinan", Body="The cooking-oil film trick plus AM/PM cross-verification solved both issues immediately. Adding both tips to next quarter's teacher notes!", CreatedAt=now.AddHours(-9) }
                ]
            },
            new()
            {
                Id="t8", Title="Structuring primary-source stations when desks cannot be moved",
                Body="Our Grade 9 rooms fit 54 armchairs wall-to-wall, so students can't physically walk between table stations. How do you run document-rotation activities smoothly in tight rows?",
                Region="Central Luzon", Author="Mayumi Guevarra", Tags="araling-panlipunan, large-class, routines",
                ResourceId="r15", CreatedAt=now.AddDays(-3), UpdatedAt=now.AddHours(-18), HelpfulReplyId="x8a",
                Replies=
                [
                    new() { Id="x8a", TopicId="t8", Author="Benjamin Tolentino", Body="Pass the folders, not the students! Put 3 copies of each folder per column and pass folders backward every 7 minutes on a chime. Zero aisle congestion.", CreatedAt=now.AddHours(-44) },
                    new() { Id="x8b", TopicId="t8", Author="Reynaldo Quijano", Body="Color-coding the folder corners (Red, Blue, Yellow, Green) also lets you see at a glance from the podium whether every row received the next source packet.", CreatedAt=now.AddHours(-20) }
                ]
            },

            // Additional rich solved, active, and unanswered discussions across regions
            new()
            {
                Id="t9", Title="Safe disposal and storage of household chemistry indicators",
                Body="After running purple-cabbage pH drops across five Grade 9 classes, the leftover extract spoils overnight without a lab refrigerator. Any tricks to make one batch last all week?",
                Region="NCR", Author="Camille Soriano", Tags="science, chemistry, zero-lab",
                ResourceId="r16", CreatedAt=now.AddHours(-16), UpdatedAt=now.AddHours(-6), HelpfulReplyId="x9a",
                Replies=
                [
                    new() { Id="x9a", TopicId="t9", Author="Hernan Delgado", Body="Soak coffee-filter strips in the concentrated cabbage extract on Sunday night and hang them to dry! Cut into 1cm test strips — they stay shelf-stable in an envelope for months.", CreatedAt=now.AddHours(-12) },
                    new() { Id="x9b", TopicId="t9", Author="Alex Rivera", Body="Adding a splash of 70% rubbing alcohol to liquid extract also extends shelf life to 4-5 days at room temperature if you still want dropper color-change demos.", CreatedAt=now.AddHours(-8) },
                    new() { Id="x9c", TopicId="t9", Author="Camille Soriano", Body="Dried indicator strips are genius — zero spills in my bag between buildings too!", CreatedAt=now.AddHours(-6) }
                ]
            },
            new()
            {
                Id="t10", Title="Prepping SHS students before our 1-hour weekly computer lab slot",
                Body="With 48 Grade 11 learners sharing 22 working PCs once a week, half our lab period used to disappear just typing tables. What unplugged prep routines save the most screen time?",
                Region="NCR", Author="Paolo Evangelista", Tags="ict, unplugged, computer-lab",
                ResourceId="r17", CreatedAt=now.AddDays(-2), UpdatedAt=now.AddHours(-10), HelpfulReplyId="x10b",
                Replies=
                [
                    new() { Id="x10a", TopicId="t10", Author="Noel Bacalso", Body="Driver-Navigator pairing with a strict 12-minute swap timer! Navigator holds the written formula checklist drafted during Monday's unplugged session.", CreatedAt=now.AddHours(-34) },
                    new() { Id="x10b", TopicId="t10", Author="Ramon Flores", Body="Pre-load the raw CSV onto every desktop via LAN shared folder before homeroom, and require pairs to show their paper cell-reference map as their 'entry ticket' to log in.", CreatedAt=now.AddHours(-14) }
                ]
            },
            new()
            {
                Id="t11", Title="Fair individual grading during Practical Research group writing",
                Body="In 8-member Grade 12 research groups, two students often end up writing the entire RRL. What lightweight accountability tools work without turning grading into policing?",
                Region="NCR", Author="Grace Manalo", Tags="research, assessment, senior-high",
                ResourceId="r18", CreatedAt=now.AddDays(-4), UpdatedAt=now.AddDays(-1), HelpfulReplyId="x11a",
                Replies=
                [
                    new() { Id="x11a", TopicId="t11", Author="Melchor Baldoza", Body="Require initialed synthesis rows (each member owns 3 studies in the matrix) plus a 60-second random oral spot-question on any row during weekly consultation.", CreatedAt=now.AddHours(-52) },
                    new() { Id="x11b", TopicId="t11", Author="Corazon Abellanosa", Body="We dedicate 30% of the milestone score to an individual in-class paragraph explaining how their assigned sources connect to the group's research gap.", CreatedAt=now.AddHours(-29) }
                ]
            },
            new()
            {
                Id="t12", Title="Helping Grade 7 learners bridge mother tongue to academic English",
                Body="Many incoming Grade 7 students understand science concepts deeply in Ilocano, Cebuano, or Hiligaynon, yet freeze when asked to write full English explanations. How do you scaffold the transition?",
                Region="Northern Mindanao", Author="Shiela Cabrera", Tags="literacy, mother-tongue, scaffolding",
                CreatedAt=now.AddHours(-20), UpdatedAt=now.AddHours(-5), HelpfulReplyId="x12b",
                Replies=
                [
                    new() { Id="x12a", TopicId="t12", Author="Marisol Villanueva", Body="Allow 'Concept First, Translate Second' in lab notebooks: left margin in mother tongue/Filipino to lock down reasoning, right column using 3 English cause-and-effect frames.", CreatedAt=now.AddHours(-15) },
                    new() { Id="x12b", TopicId="t12", Author="Lourdes Magbanua", Body="Anchor walls with bilingual cognates and verb frames ('As ___ increased, ___ decreased because...') let learners focus on evidence instead of guessing prepositions.", CreatedAt=now.AddHours(-9) },
                    new() { Id="x12c", TopicId="t12", Author="Liza Mendoza", Body="Oral rehearsal in pairs for 90 seconds before pens touch paper also doubles sentence completeness in my afternoon classes.", CreatedAt=now.AddHours(-5) }
                ]
            },
            new()
            {
                Id="t13", Title="Sharing one compound microscope across 52 Grade 8 students",
                Body="Our department currently has two functional light microscopes for the entire Grade 8 cohort. How do you structure lab day so 50 students aren't idle while waiting in line?",
                Region="Western Visayas", Author="Hernan Delgado", Tags="science, biology, large-class",
                ResourceId="r29", CreatedAt=now.AddDays(-2), UpdatedAt=now.AddHours(-8), HelpfulReplyId="x13a",
                Replies=
                [
                    new() { Id="x13a", TopicId="t13", Author="Gemma Soriano", Body="Clamp an old smartphone over the eyepiece into airplane mode and cast/display on screen, OR run 3 parallel stations: slide prep, macro hand-lens sketching, and 4-person microscope viewing.", CreatedAt=now.AddHours(-31) },
                    new() { Id="x13b", TopicId="t13", Author="Jose Dela Cruz", Body="Pre-focus and tape the stage clips lightly so bumping the table doesn't lose the specimen every three learners!", CreatedAt=now.AddHours(-13) }
                ]
            },
            new()
            {
                Id="t14", Title="Connecting geometric transformations to local cultural art",
                Body="Students used to memorize reflection and rotation rules mechanically and forget them a week later. Has anyone integrated regional weaving or carving motifs into Grade 7 geometry?",
                Region="BARMM", Author="Amirah Macarambon", Tags="mathematics, culture, geometry",
                ResourceId="r40", CreatedAt=now.AddHours(-25), UpdatedAt=now.AddHours(-7), HelpfulReplyId="x14a",
                Replies=
                [
                    new() { Id="x14a", TopicId="t14", Author="Ester Banganan", Body="Yes! In Cordillera we trace binakul and ikat weaving repeats on coordinate tracing paper — students immediately spot glide reflections and 180-degree rotations.", CreatedAt=now.AddHours(-18) },
                    new() { Id="x14b", TopicId="t14", Author="Rosario Catacutan", Body="Having learners annotate the symmetry line and transformation vector right on the border pattern makes gallery walks both mathematical and deeply respectful of heritage.", CreatedAt=now.AddHours(-7) }
                ]
            },
            new()
            {
                Id="t15", Title="Keeping afternoon classes energized during 38°C heat-index weeks",
                Body="Between 1:30 PM and 3:00 PM in April, ventilated classrooms get warm enough that lecture-heavy lessons lose everyone. What low-movement, high-engagement formats work best?",
                Region="Central Visayas", Author="Miguel Villamor", Tags="classroom-management, wellness, routines",
                ResourceId="r31", CreatedAt=now.AddDays(-3), UpdatedAt=now.AddHours(-11),
                Replies=
                [
                    new() { Id="x15a", TopicId="t15", Author="Irene Velasco", Body="Chunk into 10-minute sprints: 5 minutes visual prompt, 3 minutes seatmate whiteboard slate response, 2 minutes Hydration & Cold-Towel breathe break.", CreatedAt=now.AddHours(-40) },
                    new() { Id="x15b", TopicId="t15", Author="Corazon Abellanosa", Body="Seated choral call-and-response and pair debate cards keep energy up without raising room temperature from standing crowd movement.", CreatedAt=now.AddHours(-11) }
                ]
            },
            new()
            {
                Id="t16", Title="Quick Phil-IRI fluency follow-ups that fit inside regular Filipino periods",
                Body="After baseline reading screening identifies 12 frustration-level readers in a section of 48, how do you weave daily decoding/comprehension practice in without singling students out?",
                Region="CALABARZON", Author="Irene Velasco", Tags="filipino, literacy, remediation",
                ResourceId="r20", CreatedAt=now.AddDays(-1), UpdatedAt=now.AddHours(-6), HelpfulReplyId="x16a",
                Replies=
                [
                    new() { Id="x16a", TopicId="t16", Author="Teresita Ocampo", Body="Whole-class 8-minute ' dyad echo & partner summary' at the bell! Everyone reads in pairs simultaneously using tiered strips so nobody feels pulled out in front of peers.", CreatedAt=now.AddHours(-17) },
                    new() { Id="x16b", TopicId="t16", Author="Shiela Cabrera", Body="Tracking personal words-per-minute growth privately inside the back flap of their folder motivates struggling readers because they compete only against their own last score.", CreatedAt=now.AddHours(-6) }
                ]
            },
            new()
            {
                Id="t17", Title="Coordinating barangay hall permissions for Grade 10 DRRM walks",
                Body="We'd like our Araling Panlipunan classes to validate flood-prone street markers within 200 meters of the school gate. What parent-consent and barangay tanod protocols made approval smooth?",
                Region="CALABARZON", Author="Benjamin Tolentino", Tags="araling-panlipunan, drrm, fieldwork",
                ResourceId="r19", CreatedAt=now.AddDays(-4), UpdatedAt=now.AddDays(-2),
                Replies=
                [
                    new() { Id="x17a", TopicId="t17", Author="Dante Corpuz", Body="Invite the Barangay DRRM officer into school for Day 1 map briefing first — often they bring official hazard maps and escort a single representative scouting team.", CreatedAt=now.AddHours(-62) },
                    new() { Id="x17b", TopicId="t17", Author="Arnel Montemayor", Body="Keep 90% of data collection along learners' normal walk-home routes using observation tally cards rather than taking 50 students onto busy roads simultaneously.", CreatedAt=now.AddHours(-49) }
                ]
            },
            new()
            {
                Id="t18", Title="Optics demonstrations when cloudy days block sunlight beams",
                Body="My ray-optics lessons usually rely on a slit in the window curtain, which fails on overcast rainy mornings. What cheap battery light sources produce crisp parallel rays on a blackboard?",
                Region="SOCCSKSARGEN", Author="Rodrigo Tamayo", Tags="science, physics, offline",
                ResourceId="r37", CreatedAt=now.AddHours(-32), UpdatedAt=now.AddHours(-12),
                Replies=
                [
                    new() { Id="x18a", TopicId="t18", Author="Clarissa Dizon", Body="Tape a comb upright across a ₱45 single-LED flashlight inside a shoebox lid! Pressing the box flat against white cartolina casts five razor-sharp parallel rays.", CreatedAt=now.AddHours(-22) },
                    new() { Id="x18b", TopicId="t18", Author="Bayani Lumacad", Body="Two inexpensive keychain laser pointers rubber-banded to a wooden block also trace convergence and divergence clearly through a clear rectangular tupperware of water.", CreatedAt=now.AddHours(-12) }
                ]
            },
            new()
            {
                Id="t19", Title="Peer observation norms that help veteran and new teachers feel safe",
                Body="Some colleagues still associate classroom observation solely with RPMS rating anxiety. How did your team build trust when introducing informal 15-minute peer learning walks?",
                Region="MIMAROPA", Author="Celia Magsaysay", Tags="lac, leadership, peer-coaching",
                ResourceId="r27", CreatedAt=now.AddDays(-2), UpdatedAt=now.AddHours(-9), HelpfulReplyId="x19a",
                Replies=
                [
                    new() { Id="x19a", TopicId="t19", Author="Ana Reyes", Body="Rule #1: Master teachers and coordinators open THEIR doors first and invite newer teachers to observe a lesson they're actively experimenting with. Vulnerability sets the tone.", CreatedAt=now.AddHours(-30) },
                    new() { Id="x19b", TopicId="t19", Author="Farhana Ampatuan", Body="No checklists and zero copies to the principal's office — notes belong strictly to the host teacher and only quote student responses, never judgements.", CreatedAt=now.AddHours(-9) }
                ]
            },
            new()
            {
                Id="t20", Title="Scheduling 12 research defense groups inside two 50-minute periods",
                Body="Panel schedules at the end of Semester 1 always bottleneck when Q&A runs overtime. Have concurrent poster-defense stations worked for Practical Research 1 & 2?",
                Region="Caraga", Author="Melchor Baldoza", Tags="research, senior-high, assessment",
                ResourceId="r39", CreatedAt=now.AddDays(-3), UpdatedAt=now.AddDays(-1),
                Replies=
                [
                    new() { Id="x20a", TopicId="t20", Author="Paolo Evangelista", Body="Academic symposium format! 6 groups pin manila-paper posters simultaneously while 3 teachers circulate with a 6-minute timer each. Half the pressure, triple the depth.", CreatedAt=now.AddHours(-38) }
                ]
            },

            // 3 fresh unanswered questions so the "Needs answers" forum tab is genuinely lively and actionable!
            new()
            {
                Id="t21", Title="Adapting folk-dance space requirements when rain closes the covered court",
                Body="Our Grade 7 MAPEH performance tasks for Tinikling and Subli coincide with rainy afternoons when three PE classes share hallway landings. How do you assess footwork safely indoors?",
                Region="Central Visayas", Author="Miguel Villamor", Tags="mapeh, large-class, assessment",
                CreatedAt=now.AddHours(-7), UpdatedAt=now.AddHours(-7)
            },
            new()
            {
                Id="t22", Title="Sourcing broken small appliances safely for Grade 9 TLE diagnostics",
                Body="I want learners to practice continuity testing with multimeters on real disconnected cords and switches without any live-current hazard. What intake safety rules do your TLE shops use?",
                Region="Davao Region", Author="Bayani Lumacad", Tags="tle, safety, local-materials",
                ResourceId="r36", CreatedAt=now.AddHours(-5), UpdatedAt=now.AddHours(-5)
            },
            new()
            {
                Id="t23", Title="Bilingual parent guides for Grade 6 fraction word problems at home",
                Body="Parents told us during card day they want to help with fraction division homework but learned different steps years ago. Has anyone drafted a 1-page visual guide in Filipino or local languages?",
                Region="Ilocos Region", Author="Rafael Aquino", Tags="mathematics, parents, mother-tongue",
                ResourceId="r24", CreatedAt=now.AddHours(-3), UpdatedAt=now.AddHours(-3)
            }
        };

        // Ensure EVERY published resource (including legacy r1, r3, r4, r5, r8, r10, r11, r12 and new r13..r40) has a real TXT, PDF, or DOCX attachment!
        var attachments = new List<SeedAttachment>
        {
            // Missing attachments for legacy r1, r3, r4, r5, r8, r10, r11, r12
            new("r1", "low-cost-water-quality-investigation-g8.pdf", """
                OBJECTIVE: Compare turbidity, odor, pH indicator color, and suspended solids across three local water samples (tap, rainwater collector, canal/stream) without electronic probes.
                MATERIALS PER GROUP: 3 clear recycled jars, newspaper print strip (turbidity Secchi check), purple cabbage or hibiscus petal indicator solution, coffee filter cone, ruler.
                PROCEDURE: (1) Place newspaper text beneath each jar and measure water depth where letters blur. (2) Filter 100 mL through paper cone and inspect residue. (3) Add 10 drops natural indicator and record pH range.
                ASSESSMENT RUBRIC: Claim supported by all 3 recorded observables (4 pts), clear control comparison (3 pts), safe sample handling and handwashing (3 pts).
                """, "PDF", "Alex Rivera · Mabini Integrated School (CALABARZON) · Grade 8 Science"),
            new("r3", "community-stories-reading-guide-g5.docx", """
                STEP 1 — FAMILY STORY COLLECTION: Learners interview a grandparent, parent, or neighbor using three mother-tongue prompts about an unforgettable community event or livelihood craft.
                STEP 2 — SHARED TRANSCRIPTION & VOCABULARY BRIDGE: Pairs highlight five vivid Cebuano/local terms and build a context-clue anchor chart for their English narrative retelling.
                STEP 3 — FLUENCY READERS THEATER: Groups perform 2-minute expressive readings focusing on pacing, phrasing, and respectful listening.
                """, "DOCX", "Liza Mendoza · Davao City National High School (Davao Region) · Grade 5 English"),
            new("r4", "gulayan-sa-paaralan-data-notebook-g7.pdf", """
                WEEKLY OBSERVATION LOG: Record plot ID, crop variety (pechay, kangkong, okra), stem height (mm), leaf count, soil moisture check, and pest observations every Tuesday and Friday.
                GRAPHING & ANALYSIS: Plot mean weekly growth curves for compost-mulched vs. unmulched beds on grid paper. Compute rate of change per week.
                COMMUNITY SHOWCASE: Draft a 1-paragraph harvest recommendation for the school canteen and Gulayan coordinator.
                """, "PDF", "Jose Dela Cruz · Cebu City Science High School (Central Visayas) · Grade 7 Science"),
            new("r5", "lac-peer-coaching-circle-starter-kit.pdf", """
                45-MINUTE MONTHLY LAC AGENDA (15-15-15 PROTOCOL):
                - Minutes 0-5: Norms check — curiosity over evaluation; focus on learner evidence, never teacher blame.
                - Minutes 5-20 (Case Spotlight): One volunteer shares an authentic 5-minute classroom bottleneck and 3 anonymized student work samples.
                - Minutes 20-35 (Collegial Brainstorm): Peers ask clarifying questions first, then propose low-prep adaptations tested in similar sections.
                - Minutes 35-45 (Commitment): Everyone writes one concrete routine to test before next month's circle.
                """, "PDF", "Ana Reyes · Iloilo National High School (Western Visayas) · Professional Learning"),
            new("r8", "structured-peer-reading-stations-g5.txt", """
                GUROUP CLASSROOM RESOURCE — STRUCTURED PEER-READING STATIONS (GRADES 4-6)
                Author: Teresita Ocampo · Leyte National High School (Eastern Visayas) · CC BY-SA 4.0
                Classroom Requirements: Offline, Low-print

                20-MINUTE REMEDIATION BLOCK:
                - Coach & Reader Roles (8 mins): Partner A reads one paragraph aloud; Partner B points
                  silently and uses the 'Pause, Prompt, Praise' card when a word stalls for 3 seconds.
                - Switch Roles & Retell (8 mins): Swap roles for paragraph 2, then summarize who/what/why
                  in English or Waray before writing a 2-sentence comprehension ticket.
                - Self-Graphing (4 mins): Color today's accuracy bar inside the reading folder flap.
                """),
            new("r10", "bilingual-essay-scaffolding-bridge-g10.docx", """
                ACTION RESEARCH SUMMARY: Across 142 Grade 10 learners, allowing a 7-minute thesis-and-evidence outline in Filipino/Ilocano prior to English drafting raised rubric coherence scores by 28%.
                GRAPHIC ORGANIZER: Column A (isyu at paninindigan), Column B (dalawang patunay mula sa teksto), Column C (English academic transition frames: Furthermore, Consequently, On the other hand).
                TEACHER IMPLEMENTATION TIP: Grade the bilingual outline for logic before learners write full English paragraphs.
                """, "DOCX", "Marisol Villanueva · Ilocos Norte National High School (Ilocos Region) · Grade 10 Filipino"),
            new("r11", "barangay-oral-history-civic-debate-g11.docx", """
                PART 1 — ORAL HISTORY ETHICS & CONSENT: Plain-language consent script, respectful interviewing checklist, and archival source citation format for municipal elders.
                PART 2 — ASIAN PARLIAMENTARY DEBATE RUBRIC: 3-minute constructive speeches connecting local historical turning points to contemporary youth governance issues.
                """, "DOCX", "Dante Corpuz · Cagayan National High School (Cagayan Valley) · Grade 11 Araling Panlipunan"),
            new("r12", "inclusive-classroom-circle-peace-ed-g8.txt", """
                GUROUP CLASSROOM RESOURCE — INCLUSIVE CLASSROOM CIRCLE PROMPTS (GRADE 8 VALUES ED)
                Author: Farhana Ampatuan · Cotabato City National High School (BARMM) · CC BY 4.0
                Classroom Requirements: Offline, Large class

                15-MINUTE HOMEROOM CIRCLE PROTOCOL:
                1. Agreements: Speak from personal experience, listen to understand, right to pass.
                2. Opening Check-in (1 word): "What value helped your family through a tough week?"
                3. Scenario Dialogue: Small concentric circles of 8 discuss how to welcome a transferee
                   who speaks a different home language or practices different traditions.
                4. Closing Appreciation: Acknowledge one classmate who helped the row stay focused.
                """),

            // Attachments for r13..r40 across PDF, DOCX, and TXT
            new("r13", "monsoon-rain-gauge-flood-log-g8.pdf", """
                CALIBRATION: Cut top third of a straight-walled 1.5L bottle, invert as funnel, add 2 cm gravel ballast and fill water to a marked 0 mm baseline strip. Add 3 drops cooking oil to prevent evaporation.
                DAILY HABAGAT LOG: Record 7:00 AM and 4:00 PM millimeter depth, sky cover, and barangay canal water-level color code (Green / Yellow / Orange).
                DATA SYNTHESIS: Compare 10-day cumulative rainfall against PAGASA regional advisories.
                """, "PDF", "Renato Pangilinan · Marcelo H. del Pilar NHS (Central Luzon) · Grade 8 Science"),
            new("r14", "cardboard-fault-block-seismic-table-g10.txt", """
                GUROUP CLASSROOM RESOURCE — CARDBOARD FAULT-BLOCK & SEISMIC WAVE TABLE (GRADE 10)
                Author: Clarissa Dizon · Pampanga High School (Central Luzon) · CC BY 4.0
                Classroom Requirements: Offline, Local materials

                MATERIALS PER GROUP:
                - 3 stacked corrugated cardboard rectangles (20 x 12 cm), cutter/scissors, colored chalk,
                  masking tape, 10 paper-clip 'houses' for shake-table testing.

                TASKS:
                1. Slice block diagonally at 60 degrees; trace matching rock strata across the front face.
                2. Model hanging-wall vs. footwall displacement under tension (normal), compression (reverse),
                   and horizontal shear (strike-slip).
                3. Compare PHIVOLCS Earthquake Intensity Scale (PEIS) descriptors at 5 cm vs. 25 cm from fault.
                """),
            new("r15", "central-luzon-rice-granary-stations-g9.docx", """
                STATION A — MUNICIPAL HARVEST LEDGER: Compare palay yield per hectare across irrigated vs. rain-fed barangays.
                STATION B — FARMER INPUT COST CARD: Compute how fuel and fertilizer price shifts change net household income.
                STATION C — COOPERATIVE DRYING & MILLING: Analyze why post-harvest storage changes bargaining power during peak harvest weeks.
                STATION D — POLICY PROPOSAL EXIT SLIP: Draft two evidence-backed local agricultural support priorities.
                """, "DOCX", "Mayumi Guevarra · Tarlac National High School (Central Luzon) · Grade 9 Araling Panlipunan"),
            new("r16", "microscale-cabbage-ph-titration-g9.pdf", """
                ZERO-GLASSWARE SETUP: Slip the printed 6x4 reaction grid inside a clear plastic report cover. Each circle holds just 3 drops of test solution + 2 drops purple cabbage indicator.
                COLOR REFERENCE SCALE: Red/Pink (pH 2-3 calamansi/vinegar), Purple (pH 7 distilled water), Blue-Green (pH 8-9 baking soda), Green-Yellow (pH 11-12 laundry soap).
                CLEANUP: Wipe plastic sleeve with damp tissue into wash bucket — 50 learners finish and reset in under 35 minutes!
                """, "PDF", "Camille Soriano · Quezon City Science High School (NCR) · Grade 9 Science"),
            new("r17", "unplugged-paper-spreadsheet-simulation-g11.txt", """
                GUROUP CLASSROOM RESOURCE — PAPER SPREADSHEET & DATA-CLEANING SIMULATION (SHS ICT)
                Author: Paolo Evangelista · Manila Science High School (NCR) · CC BY 4.0

                PART 1: SPOT THE 5 DIRTY-DATA BUGS (10 MINS)
                Inspect the 15-row Barangay Youth Survey table (Cells A1:F16). Circle mixed date formats,
                trailing spaces in barangay names, duplicate respondent IDs, and text-typed numbers.

                PART 2: WRITE & TRACE FORMULAS BY HAND (15 MINS)
                Predict exact return values for =COUNTIF(C2:C16, "Zone 4"), =AVERAGE(E2:E16), and
                =VLOOKUP(108, A2:F16, 4, FALSE). Verify during Friday's computer lab rotation.
                """),
            new("r18", "peer-review-synthesis-matrix-shs.pdf", """
                3-COLUMN SYNTHESIS MATRIX: Organize Related Literature by Research Theme (not author-by-author summaries): Theme | Converging & Diverging Findings Across 3 Studies | Unresolved Local Gap.
                15-MINUTE TRIAD CRITIQUE: Author reads gap statement aloud (2 mins); Peers check citation traceability and methodological alignment using 4 yes/not-yet criteria (10 mins); Revision plan (3 mins).
                """, "PDF", "Grace Manalo · Pasig City Science High School (NCR) · Grade 12 Practical Research"),
            new("r19", "barangay-hazard-mapping-drrm-brief-g10.pdf", """
                FIELD OBSERVATION CHECKLIST: Identify evacuation route signage, clogged drainage bottlenecks, assembly area capacity, and vulnerable household access points.
                CIVIC ACTION BRIEF (1 PAGE): Problem location, observed evidence, affected residents, and low-cost Sangguniang Kabataan / Barangay DRRMC mitigation proposal.
                """, "PDF", "Benjamin Tolentino · Cavite National High School (CALABARZON) · Grade 10 Araling Panlipunan"),
            new("r20", "filipino-reading-diagnostic-strips-g7.txt", """
                GUROUP CLASSROOM RESOURCE — 10-MINUTE FILIPINO READING DIAGNOSTIC STRIPS (GRADE 7)
                Author: Irene Velasco · Batangas National High School (CALABARZON) · License: CC0

                TEKSTO A (IMPORMATIBO — 140 SALITA): Paghahanda sa Panahon ng Habagat at Baha
                1. Literal: Anong tatlong gamit ang dapat ilagay sa emergency go-bag ayon sa talata?
                2. Paghihinuha: Bakit mahalagang patayin ang main switch bago lumikas?
                3. Kritikal: Kung ikaw ang SK chairperson sa inyong purok, paano mo ipaaabot ang babala sa mga walang internet?
                """),
            new("r21", "triangle-congruence-board-proof-cards-g8.docx", """
                GROUP PROTOCOL: Cut the 8 statement-and-reason strips per envelope. Teams of 4 arrange valid SAS, ASA, AAS, and SSS two-column proofs on the chalkboard using masking-tape magnets.
                COMMON MISCONCEPTION ALERT: Includes one deliberate 'SSA trap' distractor strip so teams must justify why non-included angles fail to guarantee congruence.
                """, "DOCX", "Rosario Catacutan · Quezon Science High School (CALABARZON) · Grade 8 Mathematics"),
            new("r22", "rice-terrace-watershed-erosion-inquiry-g7.pdf", """
                EXPERIMENTAL SETUP: Build three inclined soil trays using cut jerrycans: Tray A (bare slope), Tray B (stepped contour benches), Tray C (stepped contour benches + grass sod).
                MEASUREMENT: Pour 500 mL simulated rainfall over 20 seconds; measure collected runoff volume (mL) and dried sediment mass/depth after settling.
                INDIGENOUS KNOWLEDGE LINK: Discuss how Cordillera payoh stone walls and muyong forest crowns regulate year-round irrigation.
                """, "PDF", "Ester Banganan · Mountain Province General Comprehensive HS (CAR) · Grade 7 Science"),
            new("r23", "home-electrical-load-audit-tle-g9.txt", """
                GUROUP CLASSROOM RESOURCE — HOME ELECTRICAL LOAD AUDIT & SAFETY COSTING (GRADE 9 TLE)
                Author: Ramon Flores · Baguio City National High School (CAR) · CC BY 4.0

                FORMULA: Daily kWh = (Wattage x Hours Used per Day) / 1,000
                Monthly Cost = Daily kWh x 30 days x Local Electric Cooperative Rate (PHP/kWh)

                SAFETY INSPECTION CHECKLIST (VISUAL ONLY — DO NOT TOUCH WIRING):
                [ ] Check extension cords for overloaded multi-plug adapters ('octopus' connections).
                [ ] Verify high-wattage appliances (rice cooker, flat iron) plug directly into wall outlets.
                [ ] Propose 2 realistic habits that trim household electricity cost by 10%.
                """),
            new("r24", "visual-ratio-foldables-market-math-g6.txt", """
                GUROUP CLASSROOM RESOURCE — VISUAL RATIO FOLDABLES & UNIT-PRICE SPRINT (GRADE 6)
                Author: Rafael Aquino · Dagupan City National High School (Ilocos Region) · CC BY 4.0

                TAPE-DIAGRAM WARMUP:
                "At the Dagupan market, 3 bundles of talbos cost PHP 25, while 5 bundles cost PHP 40."
                - Draw double number lines to compare cost per 15 bundles without long division first.
                - Bilingual Ilocano/English prompt cards help pairs explain which offer saves more for a school feeding batch.
                """),
            new("r25", "harvest-breakeven-general-math-g11.docx", """
                PROBLEM SET CONTEXT: Model total production cost C(x) = fixed land-prep/irrigation fee + variable drying/hauling cost per cavan, against farmgate revenue R(x) at dry vs. wet moisture tiers.
                EXTENSION: Determine break-even yield in cavans per hectare and evaluate whether sun-drying for 2 days increases net margin despite 8% weight loss.
                """, "DOCX", "Samuel Adduru · Isabela National High School (Cagayan Valley) · Grade 11 General Mathematics"),
            new("r26", "intertidal-seagrass-quadrat-guide-g9.txt", """
                GUROUP CLASSROOM RESOURCE — INTERTIDAL SEAGRASS & MANGROVE QUADRAT GUIDE (GRADE 9)
                Author: Gemma Soriano · Puerto Princesa City National Science HS (MIMAROPA) · CC BY-SA 4.0

                1m x 1m BAMBOO & NYLON QUADRAT PROTOCOL:
                - Divide frame into 25 sub-squares (20 cm x 20 cm) using knotted twine.
                - Estimate percent seagrass blade cover, count pneumatophore shoots, and tally plastic debris items.
                - Safety rule: Conduct strictly during scheduled low tide in ankle-deep zones with closed footwear and buddy checks.
                """),
            new("r27", "lesson-study-student-thinking-tracker.pdf", """
                PEER OBSERVER BRIEF: Select 3 focal learners (one confident, one quiet, one struggling) before the 45-minute research lesson begins.
                OBSERVATION COLUMNS: Time & Task | Exact Student Words / Notebook Sketch | Where Understanding Shifted or Stalled | Question for Post-Lesson Colloquium.
                REMINDER: Never score the teacher; examine how the lesson design shaped student thinking.
                """, "PDF", "Celia Magsaysay · Oriental Mindoro National High School (MIMAROPA) · Professional Learning"),
            new("r28", "volcanic-ashfall-water-filter-lab-g9.pdf", """
                CONTEXT: Connects PHIVOLCS Alert Level 1-5 preparedness matrices with emergency household greywater pre-filtration when ashfall disrupts water districts.
                COLUMN LAYERS (BOTTOM TO TOP): Cotton cloth -> Fine washed sand -> Crushed wood charcoal -> Coarse gravel.
                CRITICAL SAFETY NOTE: Emphasize that mechanical filtration reduces turbidity/ash particles only; boiling or chlorination remains mandatory before drinking.
                """, "PDF", "Divina Imperial · Camarines Sur National High School (Bicol Region) · Grade 9 Science"),
            new("r29", "clear-tape-stomata-microscopy-g8.txt", """
                GUROUP CLASSROOM RESOURCE — CLEAR-TAPE STOMATA IMPRESSION LAB (GRADE 8 BIOLOGY)
                Author: Hernan Delgado · Capiz National High School (Western Visayas) · CC BY 4.0

                NO COVER-SLIP METHOD:
                1. Brush a thin 1 cm patch of clear nail coat on the underside of a Rhoeo discolor or gumamela leaf.
                2. Once dry (4 mins), press clear packing tape over the patch, peel gently, and stick directly onto a clean glass slide.
                3. Compare open vs. closed guard cells between sunlit morning leaves and shaded afternoon leaves.
                """),
            new("r30", "hiligaynon-filipino-spoken-poetry-g9.docx", """
                DAY 1: Sensory imagery mapping rooted in hometown sounds, harvest seasons, and family sayings in Hiligaynon and Filipino.
                DAY 2: Peer rhythm and stanza workshop focusing on metaphor, repetition, and vocal dynamics.
                DAY 3: Classroom cafe performance scored via 4-criterion peer & teacher rubric.
                """, "DOCX", "Lourdes Magbanua · Negros Occidental High School (Western Visayas) · Grade 9 Filipino"),
            new("r31", "bamboo-desk-percussion-mapeh-g7.txt", """
                GUROUP CLASSROOM RESOURCE — BAMBOO & DESK PERCUSSION RHYTHM ENSEMBLE (GRADE 7 MAPEH)
                Author: Miguel Villamor · Mandaue City Comprehensive NHS (Central Visayas) · CC BY 4.0

                3-PART LAYERING FOR 50+ LEARNERS:
                - Row Group 1 (Pulse Bass): Palm tap on desk center on Beats 1 and 3.
                - Row Group 2 (Syncopated Clave): Recycled bamboo tubes / two pencils click 3-3-2 accent pattern.
                - Row Group 3 (Call & Response Chant): Visayan folk melodic phrase over 8-measure cycle.
                """),
            new("r32", "claim-evidence-reasoning-debate-cards-g10.txt", """
                GUROUP CLASSROOM RESOURCE — 15-MINUTE CLAIM-EVIDENCE-REASONING CARDS (GRADE 10 ENGLISH)
                Author: Corazon Abellanosa · Dumaguete Science High School (Central Visayas) · CC BY 4.0

                RAPID ROW DEBATE PROTOCOL:
                - Minute 0-3: Odd rows draft a Claim + 1 text Evidence sentence; Even rows draft a Counter-claim.
                - Minute 3-9: Face opposite row partner (90 seconds each, strict chime).
                - Minute 9-15: Write a nuanced 4-sentence synthesis acknowledging the strongest opposing point.
                """),
            new("r33", "post-storm-wellness-resilience-prompts.txt", """
                GUROUP CLASSROOM RESOURCE — POST-STORM WELLNESS & RESILIENCE JOURNAL (ALL GRADES)
                Author: Milagros Abad · Tacloban City National High School (Eastern Visayas) · License: CC0

                TRAUMA-INFORMED HOMEROOM OPENER (12 MINUTES):
                - Weather Inside Check: Learners hold up 1-3 fingers quietly (1 = tired/heavy, 2 = steady, 3 = ready).
                - Grounding Prompt (Optional sharing): "Name one small act of tulungan or kindness you noticed in your neighborhood this week."
                - Boundary Reminder: Learners never have to recount frightening details; focus on safety, routine, and support contacts.
                """),
            new("r34", "chavacano-english-coastal-foodweb-g7.txt", """
                GUROUP CLASSROOM RESOURCE — COASTAL FOOD-WEB ROLE CARDS (GRADE 7 SCIENCE)
                Author: Arnel Montemayor · Zamboanga City High School Main (Zamboanga Peninsula) · CC BY 4.0

                YARN-WEB SIMULATION:
                - 24 learners wear species cards (mangrove detritus, seagrass, plankton, tamban/sardines, squid, heron, artisanal fisher).
                - Pass twine from producer to consumer. Gently tug one strand when sardines drop due to marine heatwaves and trace every organism that feels tension.
                """),
            new("r35", "cooperative-enterprise-case-study-g9.docx", """
                CASE BRIEF: Twenty-eight smallholder vegetable growers compare individual middleman farmgate sales versus pooling crates through a barangay agricultural cooperative.
                STUDENT TASK: Compute transport cost per kilo, spoilage reduction, patronage refund, and collective bargaining impact during harvest gluts.
                """, "DOCX", "Reynaldo Quijano · Misamis Oriental General Comprehensive HS (Northern Mindanao) · Grade 9 AP"),
            new("r36", "solar-bottle-bulb-dc-circuit-tle-g8.txt", """
                GUROUP CLASSROOM RESOURCE — SOLAR BOTTLE SKYLIGHT & 9V DC TROUBLESHOOTING (GRADE 8 TLE)
                Author: Bayani Lumacad · Tagum City National High School (Davao Region) · CC BY-SA 4.0

                PART A — REFRACTION SKYLIGHT MODEL:
                Fit a clear water-filled bottle + capful of bleach through a dark cardboard shoebox roof; compare interior lux/readability vs. an uncovered pinhole.

                PART B — 9V SERIES-PARALLEL FAULT CARDS:
                Diagnose open switches, reversed LED polarity, and short circuits safely using 9V batteries and 330-ohm resistors.
                """),
            new("r37", "zero-electricity-ray-optics-g10.pdf", """
                SHOEBOX RAY COMB: Stand a wide-tooth comb across a vertical window slit or single-LED flashlight inside a box lid on white cartolina to project 5 crisp parallel light beams.
                EXPERIMENTS: (1) Verify angle of incidence = angle of reflection with flat pocket mirrors. (2) Use curved clear plastic bottles filled with water as cylindrical convex lenses to measure focal length.
                """, "PDF", "Rodrigo Tamayo · Koronadal National Comprehensive HS (SOCCSKSARGEN) · Grade 10 Science"),
            new("r38", "fisheries-catch-quartiles-dataset-g10.txt", """
                GUROUP CLASSROOM RESOURCE — FISHERIES CATCH STATISTICS & QUARTILES (GRADE 10 MATH)
                Author: Rowena Tupas · General Santos City National High School (SOCCSKSARGEN) · CC BY 4.0

                AUTHENTIC 16-MONTH LANDING TABLE (METRIC TONS):
                184, 210, 195, 242, 260, 178, 165, 228, 275, 290, 215, 198, 204, 248, 312, 222
                - Tasks: Order values, compute Q1, Q2 (median), Q3, interquartile range (IQR), and identify whether the 312 MT peak month qualifies as a statistical outlier.
                """),
            new("r39", "oral-research-defense-pitch-clinic-g12.pdf", """
                3-MINUTE STRUCTURED DEFENSE PITCH: (0:00-0:45) Local Problem & Gap, (0:45-1:45) Sampling & Instrument Rigor, (1:45-2:30) Key Finding & Table, (2:30-3:00) Actionable School/Community Recommendation.
                PANEL SCORING RUBRIC: Methodological validity (35%), Evidence clarity (30%), Concise Q&A defense by all members (25%), Ethical compliance (10%).
                """, "PDF", "Melchor Baldoza · Agusan National High School (Caraga) · Grade 12 Practical Research"),
            new("r40", "okir-geometric-symmetry-tessellations-g7.pdf", """
                CULTURAL & MATHEMATICAL CONNECTION: Examine traditional Maranao okir border friezes (armalis, matilak, dapal) with respect for cultural meaning while identifying mathematical frieze symmetries.
                GRID-PAPER INVESTIGATION: Construct a base motif inside a 4x4 square and generate border strips via pure translation, horizontal reflection, and 180-degree half-turn rotation.
                """, "PDF", "Amirah Macarambon · Marawi City National High School (BARMM) · Grade 7 Mathematics")
        };

        // Target endorsement counts (max 19 = 18 peer accounts + demo teacher account) for natural, varied credibility
        var endorsementTargets = new Dictionary<string, int>
        {
            ["r7"] = 18, ["r9"] = 19, ["r16"] = 17, ["r2"] = 16, ["r6"] = 15, ["r5"] = 14, ["r20"] = 14,
            ["r18"] = 13, ["r28"] = 12, ["r32"] = 12, ["r40"] = 11, ["r1"] = 11, ["r29"] = 10, ["r37"] = 10,
            ["r17"] = 9, ["r33"] = 9, ["r12"] = 9, ["r13"] = 8, ["r27"] = 8, ["r21"] = 8, ["r8"] = 7,
            ["r22"] = 7, ["r3"] = 7, ["r39"] = 7, ["r10"] = 6, ["r14"] = 6, ["r31"] = 6, ["r4"] = 6,
            ["r19"] = 5, ["r24"] = 5, ["r36"] = 5, ["r15"] = 4, ["r23"] = 4, ["r26"] = 4, ["r11"] = 4,
            ["r25"] = 3, ["r35"] = 3, ["r38"] = 3, ["r30"] = 3, ["r34"] = 3
        };

        var topicVoteTargets = new Dictionary<string, int>
        {
            ["t4"] = 17, ["t6"] = 15, ["t9"] = 14, ["t5"] = 13, ["t12"] = 12, ["t2"] = 11, ["t10"] = 10,
            ["t13"] = 10, ["t16"] = 9, ["t14"] = 9, ["t19"] = 8, ["t7"] = 8, ["t1"] = 7, ["t11"] = 7,
            ["t8"] = 6, ["t15"] = 6, ["t18"] = 5, ["t3"] = 5, ["t17"] = 4, ["t20"] = 4, ["t21"] = 3,
            ["t22"] = 3, ["t23"] = 2
        };

        return (sampleProfiles, peerAccounts, resources, topics, extraReplies, attachments, endorsementTargets, topicVoteTargets);
    }

    public static (byte[] Bytes, string ContentType, string Format, string Extension) BuildAttachmentBytes(SeedAttachment att)
    {
        var fmt = (att.Format ?? "TXT").ToUpperInvariant();
        if (fmt == "PDF")
            return (BuildPdf(att.FileName, att.Subtitle ?? "GuroUP Classroom Resource", att.Content), "application/pdf", "PDF", ".pdf");
        if (fmt == "DOCX")
            return (BuildDocx(att.FileName, att.Subtitle ?? "GuroUP Classroom Resource", att.Content), "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "DOCX", ".docx");
        var txt = Encoding.UTF8.GetBytes(att.Content.Trim() + "\n");
        return (txt, "text/plain; charset=utf-8", "TXT", ".txt");
    }

    private static byte[] BuildDocx(string fileName, string subtitle, string content)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            XNamespace ctNs = "http://schemas.openxmlformats.org/package/2006/content-types";
            var contentTypes = new XDocument(
                new XElement(ctNs + "Types",
                    new XElement(ctNs + "Default", new XAttribute("Extension", "rels"), new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
                    new XElement(ctNs + "Default", new XAttribute("Extension", "xml"), new XAttribute("ContentType", "application/xml")),
                    new XElement(ctNs + "Override", new XAttribute("PartName", "/word/document.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"))
                ));
            WriteXml(zip, "[Content_Types].xml", contentTypes);

            XNamespace relNs = "http://schemas.openxmlformats.org/package/2006/relationships";
            var rels = new XDocument(
                new XElement(relNs + "Relationships",
                    new XElement(relNs + "Relationship", new XAttribute("Id", "rId1"), new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"), new XAttribute("Target", "word/document.xml"))
                ));
            WriteXml(zip, "_rels/.rels", rels);

            XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
            var paragraphs = new List<XElement>
            {
                new(w + "p", new XElement(w + "r", new XElement(w + "t", "GUROUP CLASSROOM RESOURCE — " + Path.GetFileNameWithoutExtension(fileName).Replace('-', ' ').ToUpperInvariant()))),
                new(w + "p", new XElement(w + "r", new XElement(w + "t", subtitle))),
                new(w + "p", new XElement(w + "r", new XElement(w + "t", "")))
            };
            foreach (var rawLine in content.Trim().Split('\n'))
            {
                var line = rawLine.Trim();
                if (line.Length > 0)
                    paragraphs.Add(new XElement(w + "p", new XElement(w + "r", new XElement(w + "t", line))));
            }
            var doc = new XDocument(new XElement(w + "document", new XElement(w + "body", paragraphs)));
            WriteXml(zip, "word/document.xml", doc);
        }
        return ms.ToArray();
    }

    private static void WriteXml(ZipArchive zip, string path, XDocument doc)
    {
        var entry = zip.CreateEntry(path);
        using var stream = entry.Open();
        using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        doc.Save(writer);
    }

    private static byte[] BuildPdf(string fileName, string subtitle, string content)
    {
        static string Esc(string s)
        {
            var sb = new StringBuilder();
            foreach (var ch in s)
            {
                if (ch is '(' or ')' or '\\') sb.Append('\\').Append(ch);
                else if (ch >= 32 && ch <= 126) sb.Append(ch);
                else sb.Append(' ');
            }
            return sb.ToString();
        }

        var wrapped = new List<string>();
        foreach (var raw in content.Trim().Split('\n'))
        {
            var words = raw.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var cur = new StringBuilder();
            foreach (var word in words)
            {
                if (cur.Length + word.Length + 1 > 82)
                {
                    wrapped.Add(cur.ToString());
                    cur.Clear();
                }
                if (cur.Length > 0) cur.Append(' ');
                cur.Append(word);
            }
            if (cur.Length > 0) wrapped.Add(cur.ToString());
            wrapped.Add("");
        }

        var stream = new StringBuilder();
        stream.AppendLine("BT");
        stream.AppendLine("/F2 13 Tf");
        stream.AppendLine("54 738 Td");
        stream.AppendLine($"({Esc("GuroUP Classroom Resource")}) Tj");
        stream.AppendLine("/F2 11 Tf");
        stream.AppendLine("0 -20 Td");
        stream.AppendLine($"({Esc(Path.GetFileNameWithoutExtension(fileName).Replace('-', ' ').ToUpperInvariant())}) Tj");
        stream.AppendLine("/F1 9.5 Tf");
        stream.AppendLine("0 -16 Td");
        stream.AppendLine($"({Esc(subtitle)}) Tj");
        stream.AppendLine("0 -12 Td");
        stream.AppendLine($"({Esc(new string('-', 86))}) Tj");
        stream.AppendLine("/F1 10 Tf");
        foreach (var line in wrapped.Take(34))
        {
            stream.AppendLine("0 -15 Td");
            stream.AppendLine($"({Esc(line)}) Tj");
        }
        stream.AppendLine("ET");
        var streamBytes = Encoding.ASCII.GetBytes(stream.ToString());

        using var ms = new MemoryStream();
        void W(string s) => ms.Write(Encoding.ASCII.GetBytes(s));
        W("%PDF-1.4\n");
        var offsets = new List<long> { 0 };

        void Obj(int id, string body)
        {
            offsets.Add(ms.Position);
            W($"{id} 0 obj\n{body}\nendobj\n");
        }

        Obj(1, "<< /Type /Catalog /Pages 2 0 R >>");
        Obj(2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
        Obj(3, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>");
        Obj(4, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
        Obj(5, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold >>");

        offsets.Add(ms.Position);
        W($"6 0 obj\n<< /Length {streamBytes.Length} >>\nstream\n");
        ms.Write(streamBytes);
        W("\nendstream\nendobj\n");

        var xrefPos = ms.Position;
        W($"xref\n0 {offsets.Count}\n");
        W("0000000000 65535 f \n");
        for (var i = 1; i < offsets.Count; i++)
            W($"{offsets[i]:D10} 00000 n \n");
        W($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF\n");
        return ms.ToArray();
    }
}
