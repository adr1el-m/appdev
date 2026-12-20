# GuroUP | Final project presentation
## COMP 019 · Group 4 · 15-minute recording guide

[Reading copy](Script-Only.md) · [Slides](https://papers.adrielmagalona.com/presentations/guroup-final.pdf) · [Live application](https://guroup.adrielmagalona.com/)

Read the spoken paragraphs, including the quoted lines. The italic cues and bracketed directions are silent. Look into the lens for the opening and closing of each section. Show the slides or application during the remaining lines. Keep the code and controls visible.

| Recording time | Presenter | Slides | Focus |
|---|---|---|---|
| 00:00–01:15 | Dean James G. Salvacion | 1–2 | Classroom problem, project name and goals |
| 01:15–02:35 | Harvey L. Buenaventura | 3–5 | Responsibilities and coordination |
| 02:35–04:40 | Timothy Gabriel Morales | 6–10 | Agile planning, development and testing |
| 04:40–07:05 | Sean Andrew M. Nevado | 11–15 | Sprint 6, deployment challenges and C# examples |
| 07:05–14:34 | Adriel M. Magalona | 16–20 | Live teacher workflow and audience question |
| 14:34–15:00 | Dean James G. Salvacion | 21 | Questions and closing |

### Rehearsal

The 1,597 spoken words take about 12 minutes and 47 seconds at 125 words per minute. Use the remaining time for screen changes, sign-in, preview loading and audience pauses. Rehearse with a stopwatch. Speak more slowly over code and pause after the question on slide 20. Leave open Q&A outside the timed recording.

Before recording, keep the host Mac awake and online. Open a fresh guest window. Check [the lesson](https://guroup.adrielmagalona.com/resources/r7), teacher sign-in, the TXT preview, [Central Luzon in the atlas](https://guroup.adrielmagalona.com/map) and [the linked discussion](https://guroup.adrielmagalona.com/discussions/t4). Return to a guest session before starting. If the public tunnel drops, use http://127.0.0.1:5189 on the host Mac. If the app is unavailable, identify slides 16–20 as recorded screenshots and continue from them.

### Criteria for the final rehearsal

- **Creativity (15%)** — Follow one classroom problem from the opening through the live lesson and two assessment choices.
- **Content and organization (20%)** — Keep the five sections in the course outline’s order. Show the C# examples in PlatformStore.cs and Api.cs before demonstrating their effect.
- **Teamwork (20%)** — Use the five named roles and story 33 to show how shared acceptance criteria helped two members test ownership.
- **Presentation (40%)** — Check every handoff, eye contact, pace, screen legibility and the guest-to-teacher transition in a complete run.
- **Audience impact (5%)** — Give classmates time to choose an assessment, invite questions, then return to the opening example.

## Dean James G. Salvacion

### 00:00 · Slide 1

*Open on Dean, then show the class size and the missing laboratory. Leave a beat after the question.*

> **[Look directly at the camera]**
>
> Good day, Sir, and good day to our classmates. I’m Dean Salvacion from Group 4. Our project is GuroUP, a shared online staffroom for Filipino teachers.

How would you teach forces and motion to 55 students without a laboratory? A teacher searching online might find dozens of activities. The difficult part is knowing which ones will work with the time, equipment, and space available.

### 00:35 · Slide 2

*Point to the arrow above the book, then the three readings of the name.*

Our name has three meanings. “Guro Up” refers to progress in teaching, represented by the upward arrow above the book. It also sounds like “grow up,” because teachers grow professionally by learning from one another. And “Guro App” describes who we designed it for. Guro means teacher in Filipino.

> **[Look directly at the camera]**
>
> Our goal is to help teachers find suitable materials and ask colleagues how to use them. Harvey will explain how we shared that work.

## Harvey L. Buenaventura

### 01:15 · Slide 3

*Show the five assignments. Point to the two areas involved in an upload.*

> **[Look directly at the camera]**
>
> I’m Harvey Buenaventura. I handled educator profiles and account permissions. I’ll use one upload to show how our responsibilities overlapped.

Adriel worked on finding, uploading, and downloading resources. Sean handled discussions and moderation. Dean worked on the regional map, and Timothy handled analytics and reports.

### 01:42 · Slide 4

*Enlarge the Azure capture. Point to the owner, acceptance criteria and verification notes for story 33.*

We used Azure DevOps to coordinate those assignments. Here’s story 33, assigned to Adriel. A teacher needs to update a document they’ve shared. My part was to check who had permission to make that change.

We put the expected behavior in the acceptance criteria and recorded the test results in the comments. That gave everyone reviewing the feature the same test to repeat.

### 02:17 · Slide 5

*Show My contributions. Allow a short pause before the handoff.*

> **[Look directly at the camera]**
>
> We checked both sides. The author’s edit survived a reload, and the server rejected an edit from a second account. Timothy will explain how we built those checks into our sprints.

## Timothy Gabriel Morales

### 02:35 · Slide 6

*Follow the upload example through requirements, design, implementation, testing and deployment.*

> **[Look directly at the camera]**
>
> I’m Timothy Morales. We followed an Agile approach. Each sprint gave us a set of user stories with specific results we could check.

For example, what should other teachers see while an author revises a published lesson? We decided that readers should keep access to the current version. That requirement led us to store the working draft separately.

We implemented the feature in C# with ASP.NET Core and SQLite. We compared the author’s view with a reader’s view, then checked the published lesson through the deployed site.

### 03:21 · Slide 7

*Show the Active row. Give the audience time to locate story 20.*

In Sprint 2, six of seven stories are resolved. The exception is story 20, which I’m responsible for. It concerns recommendations based on regional activity.

A region with few posts may simply have fewer registered teachers. We can report participation, but we need more evidence to recommend where schools need support. That’s why the story remains active.

### 03:52 · Slide 8

*Point to combined filters and regional counts.*

In Sprint 3, we made searches more precise. A teacher could combine science, Central Luzon, and a particular resource type. We also addressed how the dashboard should appear when there are no records.

### 04:10 · Slide 9

*Show the download and report stories.*

Sprint 4 covered downloads, profile permissions, regional filters, participation summaries, and the option to report inappropriate content.

### 04:20 · Slide 10

*Show the decision and export rows before cutting back to Timothy.*

> **[Look directly at the camera]**
>
> In Sprint 5, administrators could record a decision on each report. We also confirmed that signing out blocked further report downloads. Sean will cover our final sprint and the code behind these features.

## Sean Andrew M. Nevado

### 04:40 · Slide 11

*Show the Sprint 6 summary and the demo banner. Keep the status labels visible.*

> **[Look directly at the camera]**
>
> I’m Sean Nevado. In Sprint 6, we reviewed the application and added features that you’ll see during the demonstration.

Adriel’s four stories covered validation, demo access, engagement tools, quick search, and the regional atlas. Across Sprints 2 through 6, Azure DevOps lists 25 resolved stories and one active story.

### 05:07 · Slide 12

*Distinguish the two failure cases. Pause on the test result.*

We encountered two problems worth highlighting. First, an author could open a lesson in two tabs and accidentally save an older copy over a newer edit. We added a revision check so the application asks the author to reload when a conflict occurs.

Second, our public link returned a 502 error when the temporary tunnel expired. We restored the connection and added a check for changes to the tunnel address. The host Mac still needs to stay awake and online.

We also ran 105 API checks on a separate test database. All 105 passed.

### 05:55 · Slide 13

*Point to IdentityUser and CreatedAt in PlatformStore.cs.*

Our first example of object-oriented programming is inheritance. Account inherits from IdentityUser, so it already has an ID and email address. We added CreatedAt to record when the account was created.

### 06:13 · Slide 14

*Trace the three conditions in Api.cs. Stress the additional file requirement.*

For encapsulation, look at CanRead. This method holds the rule shared by the lesson and file handlers. It checks whether the resource is published, the user owns it, or the user is an administrator. Opening the file also requires a signed-in account.

### 06:36 · Slide 15

*Point to override and IsConcurrencyToken. Return to camera for the prediction.*

For polymorphism, Entity Framework calls our AppDb version of OnModelCreating. The override lets us configure Revision as a concurrency token. That helps detect the conflicting edits we saw earlier.

> **[Look directly at the camera]**
>
> As Adriel opens the same lesson twice, watch which actions become available after sign-in. That’s where you’ll see the access rules in practice.

## Adriel M. Magalona

### 07:05 · Slide 16

*Show the QR code for eight seconds while speaking. Open the live homepage in a guest window.*

> **[Look directly at the camera]**
>
> I’m Adriel Magalona. GuroUP is now live. You can scan the QR code or visit guroup.adrielmagalona.com to follow along.

I’ll start with Dean’s example. We’re preparing a Grade 7 science lesson on forces and motion for 55 students. We have no laboratory, so our first decision is whether we can run the activity with ordinary classroom materials.

### 07:35 · Slide 16

*Explore the Staffroom → Research & Resources. Apply Science, then Central Luzon. Pause after each change. Search for “bottle caps” and open Zero-lab physics.*

I’ll open the resource library as a guest. Here’s the full list. I’ll choose Science first, then narrow the results to Central Luzon. Both filters stay in effect when I add a keyword.

Let’s search for bottle caps. Here’s an activity called Zero-lab physics. Before we open the document, look at what the author has included.

The grade level matches our class. The activity works offline, uses local materials, and is suitable for a large class. The summary lists bottle caps, rubber bands, and string. We can already decide whether the supplies are within reach.

### 08:30 · Slide 17

*Show Sign in to download. Select 1-Click Demo Sign-In inside the lesson. Point to the account banner. Reopen the lesson if needed.*

Now look at the document area. I can read the description, but the button asks me to sign in before I download the file. What do you expect to change when I sign in?

I’ll use the demo teacher account. The banner now identifies the account I’m using. That email is one of the properties Sean showed us in IdentityUser.

Let’s return to the same lesson. We now have two options, Preview document and Download document. The published description was available in both views. The file handler required a signed-in user. That’s the additional access check Sean described.

### 09:30 · Slide 17

*Open Preview document. Point to the procedure, then close the preview. Use the bookmark only if the lesson is unsaved. Open Saved resources, refresh, and reopen the collection.*

I’ll preview the document so we can see the procedure. If I divide 55 students into groups of five, I’ll need eleven sets of materials. This is where I’d check what each group needs before preparing the supplies.

I can download a copy in advance if the classroom has limited internet access. I can also keep the lesson in a collection. Here it is under Saved resources.

I’ll refresh the page and open the collection again. The lesson is still there. The collection belongs to the teacher’s account, so the teacher can return to it later.

### 10:30 · Slide 18

*Open Share a resource. Enter “Force and Motion — Exit Ticket”. Point to requirements, attachment and draft controls. Close without saving or publishing on the shared account. Show My contributions.*

Now let’s look at the author’s side. Suppose I’ve used this activity and written a short assessment for the end of class. I can share that assessment with other teachers.

I’ll enter “Force and Motion — Exit Ticket” as the title. Here are the subject, grade level, region, and classroom requirements. Notice how these fields correspond to the filters we used earlier. When an author indicates that an activity works offline, another teacher can find it using that requirement.

The form accepts PDF, DOCX, and plain text files. I can keep unfinished work in a private draft. Before publication, the application checks for the required details and an attachment.

I’ll close this example and open My contributions. This is where authors manage their uploads. If I revise a published lesson, the existing copy remains available to readers while I work on the draft.

### 11:50 · Slide 19

*Open Search everything, enter “bottle caps” and show the result. Close search. Open Regional Map and select Central Luzon. Switch from Resources to Discussions to Educators.*

To find the lesson again from another page, I can use Search everything. I only remember part of the title, so I’ll enter bottle caps. The matching lesson appears without my having to repeat the library filters.

We can also start with a location. I’ll select Central Luzon in the Regional Atlas. This panel shows the educators, resources, conversations, and replies recorded for the region.

Under Resources, we can see our physics activity. I’ll switch to Discussions. Notice that Central Luzon stays selected while the list changes to questions from teachers in that region. The Educators view shows the profiles associated with the same area.

These are sample records. As Timothy explained, the figures describe activity on GuroUP. They don’t tell us how much support a school needs.

### 13:04 · Slide 20

*Open Community Forums → Solved. Open “Best low-print formative checks for 55-student sections?” Show the resource link, both replies, Helpful answer, Upvote and Follow. Pause for the audience to compare the replies.*

We have a lesson and a list of materials. We still need a way to check what 55 students have learned without printing individual quizzes.

The Solved filter shows questions with a helpful answer. This discussion links back to the activity we just reviewed.

One teacher suggests checking a few notebooks each day until everyone has received feedback. Another suggests writing a multiple-choice question on the board. Students respond together by holding up one to four fingers.

Which approach would you choose with two minutes left?

A quick vote would help me identify a concept to revisit. To understand how individual students reached their answers, I’d review their notebooks.

Teachers can upvote the discussion. The person who asked the question chooses the helpful answer. Following the thread also gives me an in-app notification when someone replies.

> **[Look directly at the camera]**
>
> We’ve gone from finding a lesson to choosing how to assess it. Dean will close with what that means for the next teacher who opens this resource.

## Dean James G. Salvacion

### 14:34 · Slide 21

*Return to Dean, then hold the closing QR code through the invitation. Begin open Q&A after the timed presentation.*

> **[Look directly at the camera]**
>
> We welcome your questions. Is there a feature you’d like us to revisit?

Consider what the next teacher will find alongside that lesson.

> **[Look directly at the camera]**
>
> One teacher shared an activity. Another shared a way to assess 55 students. With GuroUP, the next teacher can use both. Thank you.
