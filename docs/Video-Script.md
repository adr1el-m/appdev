# GuroUP | Final project presentation
## COMP 019 · Group 4 · 20-minute recording guide

[Reading copy](Script-Only.md) · [Slides](https://papers.adrielmagalona.com/presentations/guroup-final.pdf) · [Live application](https://guroup.adrielmagalona.com/)

Read the spoken paragraphs, including the quoted lines. The italic cues and bracketed directions are silent. Look into the lens for the opening and closing of each section. Frame each presenter at eye level. Cut from the opening camera lines to the slides or application, then return to the presenter for the handoff. Keep the code and controls visible. Speak more slowly over the C# examples and pause before revealing each demo result.

| Recording time | Presenter | Slides | Focus |
|---|---|---|---|
| 00:00–01:45 | Dean James G. Salvacion | 1–2 | Classroom problem, project name and goals |
| 01:45–03:25 | Harvey L. Buenaventura | 3–5 | Responsibilities and coordination |
| 03:25–06:30 | Timothy Gabriel Morales | 6–10 | Agile planning, development and testing |
| 06:30–09:50 | Sean Andrew M. Nevado | 11–15 | Sprint 6, deployment challenges and C# examples |
| 09:50–19:10 | Adriel M. Magalona | 16–20 | Live teacher workflow and viewer prompt |
| 19:10–20:00 | Dean James G. Salvacion | 21 | Live demo invitation and closing |

### Rehearsal

Target 20:00 total video runtime. At 125 words per minute, the 2,102 spoken words take about 16:49. The remaining 3:11 covers screen changes, reading time, the sign-in and preview, and brief viewer pauses. These are rehearsal estimates. Time a complete run and adjust pauses at the handoffs. Start Adriel’s demo at 09:50 and return to Dean at 19:10.

Before recording, keep the host Mac awake and online. Open a fresh guest window. Check [the lesson](https://guroup.adrielmagalona.com/resources/r7), teacher sign-in, the TXT preview, [Central Luzon in the atlas](https://guroup.adrielmagalona.com/map) and [the linked discussion](https://guroup.adrielmagalona.com/discussions/t4). Return to a guest session before starting. If the public tunnel drops, use http://127.0.0.1:5189 on the host Mac. If the app is unavailable, identify slides 16–20 as recorded screenshots and continue from them.

Record in a clean browser window with no personal tabs visible. Leave a brief beat so viewers can compare the two answers before revealing the helpful one. Avoid entering personal information or uploading student work.

### Criteria for the final rehearsal

- **Creativity (15%)** — Follow one classroom problem from the opening through the live lesson and two assessment choices.
- **Content and organization (20%)** — Keep the five sections in the course outline’s order. Show the C# examples in PlatformStore.cs and Api.cs before demonstrating their effect.
- **Teamwork (20%)** — Use the five named roles and story 33 to show how shared acceptance criteria helped two members test ownership.
- **Presentation (40%)** — Check every handoff, eye contact, pace, screen legibility and the guest-to-teacher transition in a complete run.
- **Audience impact (5%)** — Give viewers a beat to choose an assessment, invite them to try the live demo site, then return to the opening example.

## Dean James G. Salvacion

### 00:00 · Slide 1

*Open on Dean, then show the class size and the missing laboratory. Leave a beat after the question.*

> **[Look directly at the camera]**
>
> Good day, Sir. I’m Dean Salvacion from Group 4. Our project is GuroUP, a shared online staffroom for Filipino teachers.

How would you teach forces and motion to 55 students without a laboratory? A teacher searching online might find dozens of activities. The difficult part is knowing which ones will work with the time, equipment, and space available.

Can eleven groups run the activity with the supplies they have? How will the teacher check what each group understood?

### 00:46 · Slide 2

*Point to the arrow above the book, then the three readings of the name.*

Our name has three meanings. “Guro Up” refers to progress in teaching, represented by the upward arrow above the book. It also sounds like “grow up,” because teachers grow professionally by learning from one another. And “Guro App” describes who we designed it for. Guro means teacher in Filipino.

In GuroUP, the teacher who finds a lesson can also see the questions other educators have asked about it. Keeping that discussion with the resource means the next reader can use the advice even if the original author is unavailable.

> **[Look directly at the camera]**
>
> Our goal is to help teachers find suitable materials and ask colleagues how to use them. Harvey will explain how we shared that work.

## Harvey L. Buenaventura

### 01:45 · Slide 3

*Show the five assignments. Point to the two areas involved in an upload.*

> **[Look directly at the camera]**
>
> I’m Harvey Buenaventura. I handled educator profiles and account permissions. I’ll use one upload to show how our responsibilities overlapped.

Adriel worked on finding, uploading, and downloading resources. Sean handled discussions and moderation. Dean worked on the regional map, and Timothy handled analytics and reports.

### 02:11 · Slide 4

*Enlarge the Azure capture. Point to the owner, acceptance criteria and verification notes for story 33.*

We used Azure DevOps to coordinate those assignments. Here’s story 33, assigned to Adriel. A teacher needs to update a document they’ve shared. My part was to check who had permission to make that change.

We discussed edge cases in our sprint check-ins, put the expected behavior in the acceptance criteria, and recorded our test results in the comments. That gave everyone reviewing the feature the same test to repeat.

### 02:46 · Slide 5

*Open the workspace menu → My contributions. Allow a short pause before the handoff.*

The My contributions screen is the first place to check ownership. We went one step further and sent an edit directly to the API from another account. That let us verify the permission check independently of the buttons visible on screen.

> **[Look directly at the camera]**
>
> We checked both sides. The author’s edit survived a reload, and the server rejected the second account’s request. Timothy will explain how we built those checks into our sprints.

## Timothy Gabriel Morales

### 03:25 · Slide 6

*Follow the upload example through requirements, design, implementation, testing and deployment.*

> **[Look directly at the camera]**
>
> I’m Timothy Morales. We followed an Agile approach. Each sprint gave us a set of user stories with specific results we could check.

For example, what should other teachers see while an author revises a published lesson? We decided that readers should keep access to the current version. That requirement led us to store the working draft separately.

We treated that decision as an acceptance criterion. If a teacher corrected the instructions in a draft, a reader following the original link should still see the published instructions. Only after the author publishes the revision should the reader see the change.

We implemented the feature in C# with ASP.NET Core and SQLite. We compared the author’s view with a reader’s view, then checked the published lesson through the deployed site.

### 04:33 · Slide 7

*Show the Active row. Give the viewer time to locate story 20.*

In Sprint 2, six of seven stories are resolved. The exception is story 20, which I’m responsible for. It concerns recommendations based on regional activity.

A region with few posts may simply have fewer registered teachers. We can report participation, but we need more evidence to recommend where schools need support. That’s why the story remains active.

### 05:05 · Slide 8

*Point to combined filters and regional counts.*

In Sprint 3, we made searches more precise. A teacher could combine science, Central Luzon, and a particular resource type. We also addressed how the dashboard should appear when there are no records.

The other stories covered profile validation, discussion tags, and regional counts.

### 05:30 · Slide 9

*Show the download and report stories.*

Sprint 4 covered downloads, profile permissions, regional filters, participation summaries, and the option to report inappropriate content.

After a teacher flags a reply, the administrator needs to see the content and the reason for the report. That brings us to Sprint 5.

### 05:54 · Slide 10

*Show the decision and export rows before cutting back to Timothy.*

Sprint 5 also covered upload management, keyboard navigation on the map, and CSV exports. To test the export permissions, we downloaded a report as an administrator, signed out, and repeated the request.

> **[Look directly at the camera]**
>
> In Sprint 5, administrators could record a decision on each report. The server also blocked the report download after sign-out. Sean will cover our final sprint and the code behind these features.

## Sean Andrew M. Nevado

### 06:30 · Slide 11

*Show the Sprint 6 summary and the demo banner. Keep the status labels visible.*

> **[Look directly at the camera]**
>
> I’m Sean Nevado. In Sprint 6, we reviewed the application and added features that you’ll see during the demonstration.

Adriel’s four stories covered validation, demo access, engagement tools, quick search, and the regional atlas. Across Sprints 2 through 6, Azure DevOps lists 25 resolved stories and one active story.

Story 37 gave reviewers access to a demo teacher account. Story 38 added the Solved filter we’ll use later.

### 07:08 · Slide 12

*Distinguish the two failure cases. Pause on the test result.*

We encountered two problems worth highlighting. First, an author could open a lesson in two tabs and accidentally save an older copy over a newer edit. We added a revision check so the application asks the author to reload when a conflict occurs.

Second, our public link returned a 502 error when the temporary tunnel expired. We restored the connection and added a check for changes to the tunnel address. The host Mac still needs to stay awake and online.

We also ran 105 API checks on a separate test database. All 105 passed.

### 07:59 · Slide 13

*Point to IdentityUser and CreatedAt in PlatformStore.cs.*

Our first example of object-oriented programming is inheritance. Account inherits from IdentityUser, so it already has an ID and email address. We added CreatedAt to record when the account was created.

### 08:19 · Slide 14

*Trace the three conditions in Api.cs. Stress the additional file requirement.*

For encapsulation, look at CanRead. This method holds the rule shared by the lesson and file handlers. It checks whether the resource is published, the user owns it, or the user is an administrator. Opening the file also requires a signed-in account.

That distinction matters if a teacher sends a colleague a link. The colleague can read the published description immediately. When they request the attachment, the application checks their sign-in status as well.

### 09:00 · Slide 15

*Point to override and IsConcurrencyToken. Return to camera for the prediction.*

For polymorphism, Entity Framework calls our AppDb version of OnModelCreating. The override lets us configure Revision as a concurrency token. That helps detect the conflicting edits we saw earlier.

Suppose both tabs opened revision three. The first save advances the record to revision four. The second tab still has revision three, so the server can flag the conflict and give the author a chance to review the newer copy.

> **[Look directly at the camera]**
>
> As Adriel opens the same lesson twice, watch which actions become available after sign-in. That’s where you’ll see the access rules in practice.

## Adriel M. Magalona

### 09:50 · Slide 16

*Show the QR code for eight seconds while speaking. Open the live homepage in a guest window.*

> **[Look directly at the camera]**
>
> I’m Adriel Magalona. GuroUP is live right now. You can pause the video to scan the QR code or visit guroup.adrielmagalona.com to explore it yourself.

I’ll start with Dean’s example. We’re preparing a Grade 7 science lesson on forces and motion for 55 students. We have no laboratory, so our first decision is whether we can run the activity with ordinary classroom materials.

### 10:24 · Slide 16

*Explore the Staffroom → Research & Resources. Apply Science, then Central Luzon. Pause after each change. Search for “bottle caps” and open Zero-lab physics.*

I’ll open the resource library as a guest. Here’s the full list. I’ll choose Science first, then narrow the results to Central Luzon. Both filters stay in effect when I add a keyword.

Let’s search for bottle caps. Here’s an activity called Zero-lab physics. Before we open the document, look at what the author has included.

The grade level matches our class. The activity works offline, uses local materials, and is suitable for a large class. The summary mentions bottle caps and rubber bands. I’ll check the full materials list in the attachment before deciding how much to prepare.

### 11:30 · Slide 17

*Point to Sign in to download, then close the reader (or click 1-Click Demo Sign-In on the top visitor banner) so the Demo Session banner with Elena Bautista and demo@guroup.example is clearly visible. Reopen Zero-lab physics.*

Now look at the document area. I can read the description, but the button asks me to sign in before I download the file. What do you expect to change when I sign in?

I’ll use the demo teacher account. The banner now identifies the account I’m using. That email is one of the properties Sean showed us in IdentityUser.

Let’s return to the same lesson. We now have two options, Preview document and Download document. The published description was available in both views. The file handler required a signed-in user. That’s the additional access check Sean described.

### 12:32 · Slide 17

*Open Preview document. Show Materials per group of 5.*

The preview lists materials for groups of five. For 55 students, we’ll need eleven sets.

Here’s the list for one group. It calls for three bottle caps, one rubber band, a ruler, masking tape, and a notebook. For our class, that works out to thirty-three bottle caps and eleven rubber bands. We can now check the supplies we have against a specific list.

*Scroll to Investigation Steps. Hold the three measurements on screen, then point to the exit ticket.*

Each group compares how far a cap travels when the rubber band is stretched two, four, and six centimeters. They repeat the trials with two caps stacked together. The final question asks what happened to the distance when the mass changed. I’ll come back to that question when we open the discussion.

*Close the preview. Point to Download document. Bookmark only if unsaved. Open the workspace menu → Saved resources. Refresh, then use the same menu to reopen the collection. If the lesson is already saved, leave it in place.*

I can download a copy in advance if the classroom has limited internet access. I can also keep the lesson in a collection. Here it is under Saved resources.

I’ll refresh the page and open the collection again. The lesson is still there. The collection belongs to the teacher’s account, so the teacher can return to it later.

### 14:20 · Slide 18

*Open Share a resource. Enter “Force and Motion — Exit Ticket”. Point to requirements, attachment and draft controls. Close without saving or publishing on the shared account. Open the workspace menu → My contributions.*

Now let’s look at the author’s side. Suppose I’ve used this activity and written a short assessment for the end of class. I can share that assessment with other teachers.

I’ll enter “Force and Motion — Exit Ticket” as the title. Here are the subject, grade level, region, and classroom requirements. Notice how these fields correspond to the filters we used earlier. When an author indicates that an activity works offline, another teacher can find it using that requirement.

The form accepts PDF, DOCX, and plain text files. I can keep unfinished work in a private draft. Before publication, the application checks for the required details and an attachment.

I’ll close this example and open My contributions. This is where authors manage their uploads. If I revise a published lesson, the existing copy remains available to readers while I work on the draft.

Saving a colleague’s resource gives me a reference to their published file. Only the author can revise it. That’s the ownership rule Harvey tested.

### 16:00 · Slide 19

*Open Search everything, enter “bottle caps” and show the result. Press Escape to close search. If Chrome only clears the text, press Escape again. Open Regional Map and select Central Luzon. Switch from Resources to Discussions to Educators.*

To find the lesson again from another page, I can use Search everything. I only remember part of the title, so I’ll enter bottle caps. The matching lesson appears without my having to repeat the library filters.

We can also start with a location. I’ll select Central Luzon in the Regional Atlas. This panel shows the educators, resources, conversations, and replies recorded for the region.

Under Resources, we can see our physics activity. I’ll switch to Discussions. Notice that Central Luzon stays selected while the list changes to questions from teachers in that region. The Educators view shows the profiles associated with the same area.

These are sample records. As Timothy explained, the figures describe activity on GuroUP. They don’t tell us how much support a school needs.

### 17:25 · Slide 20

*Open Community Forums → Solved. Open “Best low-print formative checks for 55-student sections?” Show the resource link, both replies, Helpful answer, Upvote and Follow. Leave a brief beat for the viewer to compare the replies.*

We have a lesson and a list of materials. We still need a way to check what 55 students have learned without printing individual quizzes.

The Solved filter shows questions with a helpful answer. This discussion links back to the activity we just reviewed.

One teacher suggests checking a few notebooks each day until everyone has received feedback. Another suggests writing a multiple-choice question on the board. Students respond together by holding up one to four fingers.

> **[Look directly at the camera]**
>
> With two minutes left, which would you choose for this class, a notebook check or a quick vote? What would your choice tell you?

*Leave a two-second beat for the viewer to consider both options, then return to the two answers.*

A quick vote would help me identify a concept to revisit. To understand how individual students reached their answers, I’d review their notebooks.

For the bottle-cap activity, I’d ask whether the stacked caps traveled farther, less far, or the same distance in each group’s trials. Then I’d ask each group to explain its result in writing.

Teachers can upvote the discussion. The person who asked the question chooses the helpful answer. Following the thread also gives me an in-app notification when someone replies.

> **[Look directly at the camera]**
>
> We’ve gone from finding a lesson to choosing how to assess it. Dean will close with what that means for the next teacher who opens this resource.

## Dean James G. Salvacion

### 19:10 · Slide 21

*Return to Dean, then hold the closing QR code on screen through the invitation and final line.*

> **[Look directly at the camera]**
>
> You can explore GuroUP anytime at guroup.adrielmagalona.com using the demo teacher account, and we welcome any feedback or questions you may have.

We began with a teacher preparing for 55 students without a laboratory. We now have a list of supplies for eleven groups, a procedure they can follow, and two ways to check what they learned. Both suggestions will still be available when another teacher opens the discussion.

> **[Look directly at the camera]**
>
> One teacher shared an activity. Another shared a way to assess 55 students. With GuroUP, the next teacher can use both. Thank you.
