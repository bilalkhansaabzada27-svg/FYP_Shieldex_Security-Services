USE [SuperiorSecurityGuardsDB]
GO
/****** Object:  Table [dbo].[OurServices]    Script Date: 7/27/2024 4:08:22 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OurServices](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](200) NULL,
	[Description] [nvarchar](max) NULL,
	[ParentId] [bigint] NULL,
	[SNO] [int] NULL,
	[ImageURL] [nvarchar](max) NULL,
	[PageTitle] [nvarchar](200) NULL,
	[PageKeyWords] [nvarchar](max) NULL,
	[PageDescription] [nvarchar](max) NULL,
	[ServicesCategoryId] [bigint] NULL,
 CONSTRAINT [PK_OurServices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PageContents]    Script Date: 7/27/2024 4:08:22 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PageContents](
	[PageContentId] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](200) NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[ImageURL] [nvarchar](max) NULL,
	[PageTitle] [nvarchar](200) NULL,
	[PageKeyWords] [nvarchar](max) NULL,
	[PageDescription] [nvarchar](max) NULL,
 CONSTRAINT [PK_PageContents] PRIMARY KEY CLUSTERED 
(
	[PageContentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ServicesCategory]    Script Date: 7/27/2024 4:08:22 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ServicesCategory](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](200) NULL,
	[Description] [nvarchar](max) NULL,
	[ParentId] [bigint] NULL,
	[SNO] [int] NULL,
	[ImageURL] [nvarchar](max) NULL,
	[PageTitle] [nvarchar](200) NULL,
	[PageKeyWords] [nvarchar](max) NULL,
	[PageDescription] [nvarchar](max) NULL,
 CONSTRAINT [PK_ServicesCategory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[ServicesCategory] ON 
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (1, N'Our Services', N'<p>SSG draws main pool of its manpower from armed forces of Pakistan through advertisements, direct liaison with Army Welfare Trust and District Soldier Boards. The applicants must be:</p>

<p>Ex-servicemen with a minimum service of ten years<br />
Aged between 35-45<br />
Verified exemplary character<br />
Verified &lsquo;A&rsquo; category medically<br />
Minimum 5.8 feet</p>

<p>Special Services Group and Military Police personnel are given preference in selection and are also awarded special allowances. Candidates with educational qualifications also preferred with higher salary package.</p>

<p>Credentials of candidates are sent to relevant record offices and local police for character verification as well as Ministry of Interior, Government of Pakistan and Provincial Governments for vetting of antecedents. On receipt of clearance from these authorities, the duly vetted and verified candidates are inducted in SSG work force after successful completion of training courses.</p>

<p>Comprehensive personal data of candidates is collected and stored in database along with photographs. Our database has complete up-to-date details of black-listed security personnel on industry level and is capable of detecting/checking enrollment of these individuals through scanning of fingerprints, NIC # and personal data. The current strength of our company consists of over 2800 security personnel.</p>
', NULL, 1, N'8529870356serviceimages.jpg', NULL, NULL, NULL)
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (2, N'Training Of Staff', N'<p>SSG draws main pool of its manpower from armed forces of Pakistan through advertisements, direct liaison with Army Welfare Trust and District Soldier Boards. The applicants must be:</p>

<p>Ex-servicemen with a minimum service of ten years<br />
Aged between 35-45<br />
Verified exemplary character<br />
Verified &lsquo;A&rsquo; category medically<br />
Minimum 5.8 feet</p>

<p>Special Services Group and Military Police personnel are given preference in selection and are also awarded special allowances. Candidates with educational qualifications also preferred with higher salary package.</p>

<p>Credentials of candidates are sent to relevant record offices and local police for character verification as well as Ministry of Interior, Government of Pakistan and Provincial Governments for vetting of antecedents. On receipt of clearance from these authorities, the duly vetted and verified candidates are inducted in SSG work force after successful completion of training courses.</p>

<p>Comprehensive personal data of candidates is collected and stored in database along with photographs. Our database has complete up-to-date details of black-listed security personnel on industry level and is capable of detecting/checking enrollment of these individuals through scanning of fingerprints, NIC # and personal data. The current strength of our company consists of over 2800 security personnel.</p>
', 1, 2, N'8676186659serviceimages.jpg', NULL, NULL, NULL)
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (3, N'Our Strength', NULL, NULL, 10, N'0599842667serviceimages.jpg', NULL, NULL, NULL)
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (4, N'Access Control', N'<h3>&nbsp;</h3>

<p>Superior Security Guards (Pvt.) Limited offers cutting-edge Access Control Services designed to provide robust security and controlled entry to your premises. Our access control solutions are tailored to meet the specific needs of various industries, including commercial, residential, industrial, and governmental facilities. We combine advanced technology with professional expertise to ensure that only authorized individuals can gain access to restricted areas, enhancing the overall security of your property.</p>

<p><strong>Comprehensive Access Control Solutions:</strong></p>

<p>Our access control systems encompass a wide range of technologies and devices that manage and monitor entry points. Whether you need to secure a single door or multiple access points across a large facility, we provide scalable solutions that integrate seamlessly with your existing security infrastructure.</p>

<p><strong>Biometric Access Control:</strong></p>

<ul>
	<li><strong>Fingerprint Scanners:</strong> Our fingerprint scanners offer a high level of security by using unique biometric data to verify identity. These devices are ideal for high-security areas where traditional access methods may be insufficient.</li>
	<li><strong>Facial Recognition:</strong> Our facial recognition systems provide a contactless and efficient way to manage access. These systems use advanced algorithms to accurately identify individuals, making them suitable for environments with high foot traffic.</li>
	<li><strong>Iris Scanners:</strong> For maximum security, our iris scanners offer unparalleled accuracy by analyzing the unique patterns in an individual&#39;s iris. These systems are used in areas requiring the highest level of security.</li>
</ul>

<p><strong>Card-Based Access Control:</strong></p>

<ul>
	<li><strong>Proximity Cards:</strong> Our proximity card readers provide a convenient and secure way to manage access. These systems use RFID technology to allow entry when a card is presented within a certain range.</li>
	<li><strong>Smart Cards:</strong> Smart card systems offer enhanced security features, including encrypted data storage and multi-factor authentication. These cards can be programmed for specific access levels and time-based restrictions.</li>
	<li><strong>Magnetic Stripe Cards:</strong> We offer magnetic stripe card readers for environments where a simple yet effective access control solution is needed. These systems are easy to implement and use.</li>
</ul>

<p><strong>Keypad and PIN Access Control:</strong></p>

<ul>
	<li><strong>Standalone Keypads:</strong> Our standalone keypads provide a cost-effective access control solution for smaller facilities. Users can enter a unique PIN code to gain access, ensuring only authorized individuals can enter.</li>
	<li><strong>Networked Keypads:</strong> For larger facilities, our networked keypads offer centralized control and monitoring. These systems can be integrated with other security systems for enhanced functionality.</li>
</ul>

<p><strong>Advanced Access Control Features:</strong></p>

<ul>
	<li><strong>Remote Access Management:</strong> Our access control systems can be managed remotely, allowing you to monitor and control access from anywhere. This feature is ideal for multi-site operations and facilities with off-site management.</li>
	<li><strong>Time-Based Access:</strong> We provide time-based access control solutions that allow you to set specific access times for different users. This feature is useful for managing access to areas that are only open during certain hours.</li>
	<li><strong>Audit Trails and Reporting:</strong> Our systems generate detailed audit trails and access reports, providing valuable insights into entry patterns and potential security breaches. This data can be used for security analysis and compliance purposes.</li>
</ul>

<p><strong>Integration with Other Security Systems:</strong></p>

<p>Our access control solutions can be seamlessly integrated with other security systems, including CCTV, intrusion alarms, and fire alarms. This integration enhances the overall security of your facility by providing a comprehensive security ecosystem that works together to detect and respond to threats.</p>

<p><strong>Installation and Maintenance:</strong></p>

<p>Superior Security Guards offers professional installation services to ensure that your access control systems are set up correctly and function optimally. Our team of experts provides ongoing maintenance and support to ensure the reliability and longevity of your systems. We offer regular system checks, software updates, and technical support to address any issues that may arise.</p>
', 1, 11, N'1094568499Access-Control.jpg', N'Access Control', N'Access Control', N'Access Control')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (5, N'Training of Staff', N'<p>Security staff employed by us comprises of ex-armed forces personnel and are fully trained. However a short training course of three weeks is mandatory for all applicants which includes Introduction to Latest security techniques, Awareness of commonly used criminal techniques, Guard duties &amp; responsibilities, Maintenance of post logs, Psychological warfare and Use of weapons, metal detectors, fire fighting equipment, explosive detectors (to select group only) and communication equipment.<br />
<br />
Lectures on motivation and public dealing are also delivered to them. Firing practice is carried out at the areas designated by the District Administration. After successfully completing the training course, the security personnel acquire on-job-training with special emphasis on client requirements. Staff is comprehensively briefed about client&rsquo;s own security plan, if any along with actual and live drills.<br />
<br />
We are also arranging short courses (training) for our employees at APSAA (All Pakistan Security Agencies Association) Training School.</p>
', 3, 1, N'', N'Training of Staff', N'Training of Staff', N'Training of Staff')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (6, N'Conventional Services', N'<p><strong>SSGPL</strong>&nbsp;Training Centre imparts requisite training and competence to its security staff. Our training program comprises a comprehensive curriculum, instructional videos and on-job training. It imparts better knowledge of guard duties and responsibilities. It inculcates professionalism, trains and prepares security staff to perform their duties effectively to safeguard client&rsquo;s property and life. SSGPL training also generates sense of attachment among buddies that brings about the team effort to perform better individually as well as collectively.<br />
<br />
<strong>SSGPL</strong>&nbsp;training motivates participants to feel pride in their job and clears all doubts about their powers while performing duties.<br />
<br />
<strong>SSGPL</strong>&nbsp;training program covers five sections:<br />
<br />
&bull; Basic Training<br />
&bull; Firearms Qualification<br />
&bull; Security Equipment and its Appropriate Use<br />
&bull; Monitoring Systems &amp; Techniques<br />
&bull; Annual Re-certification</p>
', 1, 12, N'', N'Conventional Services', N'Conventional Services', N'Conventional Services')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (7, N'Static Security Guard ', N'<p><strong>SSGPL&nbsp;</strong>draws main pool of its manpower from armed forces of Pakistan and imparts training to meet critical security requirements reliably and efficiently. Comprehensive personal data of security staff is collected, screened, vetted and stored in database, which ensures that no black-listed guards join our ranks.</p>
', 1, 13, N'', N'Static Security Guard Services', N'Static Security Guard Services', N'Static Security Guard Services')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (8, N'Bodyguards', N'<p>At Superior Security Guards (Pvt.) Limited, we understand that personal safety and peace of mind are paramount. Our bodyguard services are designed to provide you with the highest level of protection, ensuring your safety and security in all environments. Our professional bodyguards are highly trained, experienced, and committed to delivering exceptional service.</p>

<p><strong>Expertly Trained Professionals:</strong></p>

<p>Our bodyguards undergo rigorous training programs that cover a wide range of skills, including defensive tactics, situational awareness, conflict resolution, and first aid. They are equipped to handle any situation with professionalism and discretion. Our team includes former military personnel, law enforcement officers, and security experts who bring a wealth of knowledge and experience to their roles.</p>

<p><strong>Personalized Protection Plans:</strong></p>

<p>We recognize that each client has unique security needs. Our approach involves a thorough assessment of your specific requirements, lifestyle, and potential threats. Based on this assessment, we develop a customized protection plan tailored to ensure your safety. Whether you need short-term protection for a specific event or long-term security, our bodyguards will provide a solution that meets your needs.</p>

<p>&nbsp;</p>
', 1, 14, N'', N'Bodyguards', N'Bodyguards', N'Bodyguards')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (9, N'Cash in Transit Services', N'<p>At Superior Security Guards (Pvt.) Limited, we offer reliable and secure Cash in Transit (CIT) services designed to ensure the safe transportation of your valuable assets. Our comprehensive CIT solutions are tailored to meet the specific needs of businesses and financial institutions, providing peace of mind through professional, efficient, and secure handling of cash and other high-value items.</p>

<p><strong>Secure Transportation Solutions:</strong></p>

<p>Our CIT services encompass the secure collection, transportation, and delivery of cash, precious metals, important documents, and other valuable items. We employ armored vehicles, advanced security technologies, and highly trained personnel to guarantee the utmost security during transit. Our fleet of armored vehicles is equipped with state-of-the-art tracking systems, ensuring real-time monitoring and communication throughout the journey.</p>

<p><strong>Highly Trained Security Personnel:</strong></p>

<p>The backbone of our CIT services is our team of skilled security professionals. Each member of our CIT team undergoes extensive training in security protocols, defensive driving, crisis management, and risk assessment. Our personnel are trained to handle high-pressure situations with composure and professionalism, ensuring the safety of your assets at all times. Many of our team members have backgrounds in law enforcement or the military, bringing a wealth of experience and expertise to their roles.</p>

<p><strong>Rigorous Safety Protocols:</strong></p>

<p>At Superior Security Guards, we adhere to stringent safety protocols to mitigate risks and ensure the secure handling of cash and valuables. Our procedures include meticulous planning, route analysis, and risk assessments to identify potential threats and vulnerabilities. By implementing proactive measures, we minimize the likelihood of incidents and enhance the security of your assets during transit.</p>

<p><strong>Real-Time Tracking and Communication:</strong></p>

<p>We utilize advanced tracking and communication systems to provide real-time updates and maintain constant vigilance during transit. Our vehicles are equipped with GPS tracking, enabling us to monitor their location and status throughout the journey. This technology allows us to respond promptly to any emergencies and ensure seamless coordination between our security personnel and dispatch centers.</p>
', 1, 15, N'', NULL, NULL, NULL)
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (10, N'Security Equipment', N'<p>At Superior Security Guards (Pvt.) Limited, we provide a comprehensive range of advanced security equipment designed to enhance the safety and security of your premises. Our state-of-the-art security solutions cater to various sectors, including residential, commercial, industrial, and governmental facilities. We are committed to delivering high-quality, reliable, and innovative security products to meet your specific needs.</p>

<p><strong>Comprehensive Security Solutions:</strong></p>

<p>Our security equipment portfolio includes a wide variety of products that address all aspects of physical security. Whether you need surveillance systems, access control devices, alarm systems, or personal protection equipment, we have the expertise and inventory to provide the best solutions for your security challenges.</p>

<p><strong>Surveillance Systems:</strong></p>

<ul>
	<li><strong>CCTV Cameras:</strong> We offer a wide range of high-definition CCTV cameras, including dome cameras, bullet cameras, PTZ cameras, and thermal cameras. Our CCTV solutions provide clear and detailed video footage, ensuring continuous monitoring and recording of your premises.</li>
	<li><strong>Network Video Recorders (NVRs):</strong> Our NVRs are designed to manage and store video data from multiple cameras, providing easy access and playback of recorded footage. They are equipped with advanced features such as motion detection, remote viewing, and data encryption.</li>
	<li><strong>Video Management Software (VMS):</strong> Our VMS solutions offer comprehensive control and management of surveillance systems. The software allows for real-time monitoring, video analytics, and seamless integration with other security systems.</li>
</ul>
', 1, 16, N'', NULL, NULL, NULL)
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (11, N'Mobile Escorts', N'<p>Superior Security Guards (Pvt.) Limited offers top-tier Mobile Escort Services, designed to provide unparalleled protection and peace of mind for individuals, assets, and vehicles during transit. Our mobile escort services are ideal for ensuring safe passage through potentially high-risk areas, transporting valuable assets, or providing personal security for high-profile clients. We combine highly trained security personnel with advanced technology to deliver exceptional security solutions.</p>

<p><strong>Expert Security Personnel:</strong></p>

<p>Our mobile escort teams are composed of highly trained and experienced security professionals. Each member of our team undergoes rigorous training in defensive driving, risk assessment, tactical maneuvers, and emergency response. Many of our personnel have backgrounds in law enforcement or the military, bringing a wealth of experience and expertise to their roles. They are adept at identifying potential threats and taking proactive measures to mitigate risks.</p>

<p><strong>Customized Escort Plans:</strong></p>

<p>We understand that each client has unique security needs. Our approach involves a thorough assessment of your specific requirements, potential risks, and preferred routes. Based on this assessment, we develop customized escort plans tailored to ensure the highest level of safety and security. Whether you need a one-time escort for a specific journey or ongoing services, our team will provide a solution that meets your needs.</p>
', 1, 17, N'', N'Mobile Escorts', N'Mobile Escorts', N'Mobile Escorts')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (12, N'Event Management', N'<h3>Superior Security Guards (Pvt.) Limited offers comprehensive Event Management Services designed to ensure the safety, security, and smooth operation of your events. Whether you are hosting a corporate gathering, private party, public festival, or high-profile conference, our expert team is equipped to handle all aspects of event security and logistics, allowing you to focus on the success of your event.</h3>

<p><strong>Holistic Security Solutions:</strong></p>

<p>Our event management services cover every facet of security, from initial planning and risk assessment to on-the-day management and post-event analysis. We provide a tailored approach to meet the specific needs and challenges of each event, ensuring a secure and enjoyable experience for all attendees.</p>

<p><strong>Pre-Event Planning and Risk Assessment:</strong></p>

<p>Successful event management begins with thorough planning and risk assessment. Our team works closely with event organizers to understand the unique requirements and potential security risks associated with the event. This includes venue analysis, crowd management strategies, and contingency planning. We develop comprehensive security plans that address all potential scenarios, ensuring preparedness and proactive risk mitigation.</p>

<p><strong>Highly Trained Security Personnel:</strong></p>

<p>Our security personnel are highly trained professionals with extensive experience in event security. They are adept at managing large crowds, handling emergencies, and ensuring the safety of VIPs and guests. Our team members undergo continuous training in areas such as access control, conflict resolution, and emergency response, ensuring they are well-prepared to handle any situation.</p>

<p><strong>Access Control and Crowd Management:</strong></p>

<p>Effective access control and crowd management are crucial for maintaining security at events. We implement robust access control measures, including ticket verification, ID checks, and security screening, to ensure that only authorized individuals gain entry. Our crowd management strategies are designed to facilitate smooth movement, prevent overcrowding, and ensure the safety and comfort of all attendees.</p>

<p><strong>Advanced Surveillance and Monitoring:</strong></p>

<p>We utilize advanced surveillance technology to monitor event venues in real-time. Our CCTV systems, along with strategically placed security personnel, provide comprehensive coverage of the event space. This allows us to quickly identify and address any security issues, ensuring a safe environment for all participants.</p>

<p><strong>Emergency Response and Medical Services:</strong></p>

<p>In the event of an emergency, our team is trained to respond swiftly and effectively. We have detailed emergency response plans in place, covering scenarios such as medical emergencies, fire incidents, and security threats. Our personnel are equipped with first aid training and work closely with local emergency services to provide prompt medical assistance when needed.</p>

<p><strong>VIP Protection:</strong></p>

<p>For events involving high-profile guests or VIPs, we offer specialized protection services. Our VIP protection team is trained in close protection, threat assessment, and secure transportation. We ensure the safety and privacy of VIPs, allowing them to participate in the event with confidence and peace of mind.</p>
', 1, 18, N'', N'Event Management', N'Event Management', N'Event Management')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (13, N'Response Services', N'<h3>Superior Security Guards (Pvt.) Limited offers comprehensive Response Services designed to provide rapid and effective response to security incidents, emergencies, and potential threats. Our highly trained and equipped response teams are dedicated to ensuring the safety and security of your premises, assets, and personnel. We combine advanced technology with professional expertise to deliver prompt and reliable response services tailored to your specific needs.</h3>

<p><strong>24/7 Alarm Response:</strong></p>

<p>Our 24/7 Alarm Response Services ensure that any security alarms triggered at your premises are responded to immediately. Whether it&rsquo;s a fire alarm, intrusion alarm, or any other security alert, our response team is ready to act. We monitor your alarm systems around the clock and deploy our response units to your location at the first sign of a potential threat.</p>

<p><strong>Rapid Incident Response:</strong></p>

<p>In the event of a security incident, time is of the essence. Our rapid response teams are trained to handle a wide range of situations, including break-ins, vandalism, fire, and medical emergencies. Equipped with advanced communication tools and transportation, our teams are dispatched promptly to assess and address the situation, minimizing potential damage and ensuring safety.</p>

<p><strong>Mobile Patrol Services:</strong></p>

<p>Our Mobile Patrol Services provide a visible security presence and proactive deterrence against crime. Our patrol units conduct regular and random checks of your premises, ensuring that all areas are secure. Mobile patrols can be customized to meet your specific needs, whether it&rsquo;s regular patrols at set intervals or random visits to keep potential intruders off guard.</p>

<p><strong>Emergency Response Planning:</strong></p>

<p>We work with you to develop comprehensive emergency response plans tailored to your specific needs and potential risks. Our plans cover a wide range of scenarios, including natural disasters, security breaches, and medical emergencies. We ensure that your staff is trained and prepared to respond effectively in any situation.</p>

<p><strong>On-Site Security Response:</strong></p>

<p>For clients requiring continuous on-site security, we provide dedicated response officers stationed at your premises. These officers are trained to handle all security-related issues and coordinate with our central command center for additional support when needed. On-site security response ensures immediate action and ongoing protection.</p>

<p><strong>Specialized Response Units:</strong></p>

<p>Our specialized response units are equipped to handle high-risk and complex security situations. This includes situations requiring advanced tactical response, such as active shooter incidents, hostage situations, and high-threat environments. Our specialized units are composed of highly trained professionals with extensive experience in dealing with critical security incidents.</p>

<p><strong>Advanced Technology Integration:</strong></p>

<p>To enhance the effectiveness of our response services, we integrate advanced technology such as real-time GPS tracking, mobile communication devices, and incident management software. This technology enables our response teams to coordinate efficiently, monitor incidents in real-time, and provide detailed reporting and analysis.</p>
', 1, 19, N'1094568499Access-Control.jpg', N'Response Services', N'Response Services', N'Response Services')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (14, N'Security Surveys', N'<p>Superior Security Guards (Pvt.) Limited offers comprehensive Security Survey Services designed to assess and enhance the security of your premises. Our security surveys provide a thorough evaluation of your current security measures, identify vulnerabilities, and offer tailored recommendations to improve overall security. By leveraging our expertise and advanced technology, we help you create a safer environment for your assets, personnel, and visitors.</p>

<p><strong>Comprehensive Security Assessment:</strong></p>

<p>Our security surveys involve a detailed examination of your property, including physical infrastructure, access points, security systems, and operational procedures. We evaluate all aspects of your security setup to identify potential weaknesses and areas for improvement. Our goal is to provide you with a clear understanding of your security posture and actionable insights to enhance it.</p>

<p><strong>Expert Security Consultants:</strong></p>

<p>Our team of security consultants consists of highly trained and experienced professionals with extensive knowledge in various security disciplines. They bring a wealth of experience from law enforcement, military, and private security sectors, ensuring that our assessments are thorough and accurate. Our consultants work closely with you to understand your specific needs and tailor the survey accordingly.</p>

<p><strong>Key Components of a Security Survey:</strong></p>

<ol>
	<li>
	<p><strong>Physical Security Evaluation:</strong></p>

	<ul>
		<li><strong>Perimeter Security:</strong> Assessment of fencing, gates, barriers, and other perimeter defenses to ensure they effectively deter and prevent unauthorized access.</li>
		<li><strong>Access Control Systems:</strong> Evaluation of access control measures, including entry points, card readers, biometric systems, and visitor management procedures.</li>
		<li><strong>Lighting and Visibility:</strong> Analysis of lighting systems to ensure adequate illumination of critical areas, reducing the risk of unauthorized activities.</li>
	</ul>
	</li>
	<li>
	<p><strong>Security Systems Assessment:</strong></p>

	<ul>
		<li><strong>Surveillance Systems:</strong> Review of CCTV cameras, monitoring capabilities, and recording systems to ensure comprehensive coverage and effective incident documentation.</li>
		<li><strong>Alarm Systems:</strong> Evaluation of intrusion detection systems, panic alarms, and fire alarms to ensure they are functioning properly and provide timely alerts.</li>
		<li><strong>Communication Systems:</strong> Assessment of communication tools, including intercoms, radios, and emergency communication protocols.</li>
	</ul>
	</li>
	<li>
	<p><strong>Operational Security Procedures:</strong></p>

	<ul>
		<li><strong>Staff Training:</strong> Review of security personnel training programs to ensure staff are well-prepared to handle security incidents and emergencies.</li>
		<li><strong>Incident Response Plans:</strong> Evaluation of emergency response plans, evacuation procedures, and coordination with local authorities.</li>
		<li><strong>Policies and Protocols:</strong> Assessment of security policies and protocols to ensure they are comprehensive and effectively enforced.</li>
	</ul>
	</li>
	<li>
	<p><strong>Risk and Threat Analysis:</strong></p>

	<ul>
		<li><strong>Threat Identification:</strong> Identification of potential threats specific to your location, industry, and operations.</li>
		<li><strong>Vulnerability Assessment:</strong> Analysis of identified vulnerabilities and their potential impact on your security.</li>
		<li><strong>Risk Mitigation Strategies:</strong> Development of strategies to mitigate identified risks and enhance overall security.</li>
	</ul>
	</li>
</ol>

<p><strong>Customized Security Recommendations:</strong></p>

<p>Based on the findings of our security survey, we provide tailored recommendations to address identified vulnerabilities and improve your security measures. Our recommendations are practical, cost-effective, and designed to integrate seamlessly with your existing security infrastructure. We prioritize solutions that provide the highest level of protection while aligning with your operational needs and budget.</p>

<p><strong>Implementation Support:</strong></p>

<p>We offer support in implementing the recommended security enhancements. Our team can assist with the installation and integration of new security systems, training of security personnel, and development of updated security policies and procedures. Our goal is to ensure a smooth transition and effective implementation of the recommended measures.</p>

<p><strong>Ongoing Monitoring and Evaluation:</strong></p>

<p>Security needs evolve over time, and continuous monitoring and evaluation are essential to maintaining a robust security posture. We offer ongoing support to regularly assess your security measures, update risk assessments, and refine security strategies as needed. Our commitment to continuous improvement ensures that your security remains effective in the face of changing threats.</p>

<p><strong>Commitment to Excellence:</strong></p>

<p>At Superior Security Guards (Pvt.) Limited, we are dedicated to providing the highest standard of security survey services. Our expertise, attention to detail, and commitment to client satisfaction set us apart as a leading provider of security solutions. Trust us to help you create a secure environment that protects your assets, personnel, and peace of mind.</p>
', 1, 20, N'', N'Security Surveys', N'Security Surveys', N'Security Surveys')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (15, N'Future Services', N'<p>Superior Security Guards (Pvt.) Limited is committed to continuously expanding our service offerings to meet the evolving security needs of our clients. Our future services are designed to leverage cutting-edge technology, innovative approaches, and industry expertise to provide comprehensive security solutions. As we anticipate future trends and challenges in the security landscape, we are planning to introduce the following services:</p>

<ol>
	<li>
	<p><strong>Cybersecurity Solutions:</strong></p>

	<ul>
		<li>As digital threats become increasingly sophisticated, we will offer cybersecurity solutions to protect your digital assets, data, and networks. Our services will include threat detection, vulnerability assessments, network monitoring, and incident response to safeguard against cyberattacks.</li>
	</ul>
	</li>
	<li>
	<p><strong>Drone Security Patrols:</strong></p>

	<ul>
		<li>Utilizing drone technology for security patrols to enhance surveillance capabilities and monitor large areas efficiently. Drones equipped with cameras and sensors will provide real-time aerial footage and support for ground security operations.</li>
	</ul>
	</li>
	<li>
	<p><strong>Smart Home Security:</strong></p>

	<ul>
		<li>Tailored security solutions for residential properties, integrating smart home devices such as smart locks, video doorbells, and motion sensors. Remote monitoring and control through mobile apps for enhanced convenience and security management.</li>
	</ul>
	</li>
	<li>
	<p><strong>Environmental Security Monitoring:</strong></p>

	<ul>
		<li>Monitoring environmental factors such as air quality, temperature, and water levels to ensure safety and compliance with environmental regulations. Integration with security systems to detect environmental hazards and respond effectively.</li>
	</ul>
	</li>
	<li>
	<p><strong>Artificial Intelligence (AI) Security Solutions:</strong></p>

	<ul>
		<li>Implementing AI-driven analytics and predictive modeling to enhance threat detection, anomaly detection, and behavioral analysis. AI algorithms will optimize security operations and improve response times to potential security incidents.</li>
	</ul>
	</li>
	<li>
	<p><strong>Integrated Security Management Systems:</strong></p>

	<ul>
		<li>Comprehensive platforms that integrate various security systems, including access control, video surveillance, and alarm systems, into a centralized management system. This will streamline operations, improve efficiency, and provide a unified view of security status.</li>
	</ul>
	</li>
	<li>
	<p><strong>Biometric Identification Services:</strong></p>

	<ul>
		<li>Advanced biometric solutions for identity verification and access control, including facial recognition, iris scanning, and voice recognition. These technologies will enhance security accuracy and reduce reliance on traditional access methods.</li>
	</ul>
	</li>
	<li>
	<p><strong>Virtual Security Services:</strong></p>

	<ul>
		<li>Remote monitoring and management of security systems and surveillance footage through virtual security platforms. Real-time alerts, video analytics, and virtual patrols to ensure continuous protection without the need for on-site personnel.</li>
	</ul>
	</li>
	<li>
	<p><strong>Training and Awareness Programs:</strong></p>

	<ul>
		<li>Educational programs and workshops on security best practices, emergency response procedures, and cybersecurity awareness for employees and individuals. Empowering clients with knowledge to enhance overall security resilience.</li>
	</ul>
	</li>
</ol>

<p><strong>Commitment to Innovation and Excellence:</strong></p>

<p>At Superior Security Guards (Pvt.) Limited, we are dedicated to pushing the boundaries of security innovation and delivering excellence in all our services. Our future services will continue to prioritize client safety, operational efficiency, and technological advancement. We remain committed to partnering with our clients to address their unique security challenges and provide solutions that meet their evolving needs.</p>
', 1, 21, N'', N'Future Services', N'Future Services', N'Future Services')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (16, N'Procurement Manpower', N'<p>SSG draws main pool of its manpower from armed forces of Pakistan through advertisements, direct liaison with Army Welfare Trust and District Soldier Boards. The applicants must be:</p>

<p>Ex-servicemen with a minimum service of ten years<br />
Aged between 35-45<br />
Verified exemplary character<br />
Verified &lsquo;A&rsquo; category medically<br />
Minimum 5.8 feet</p>

<p>Special Services Group and Military Police personnel are given preference in selection and are also awarded special allowances. Candidates with educational qualifications also preferred with higher salary package.</p>

<p>Credentials of candidates are sent to relevant record offices and local police for character verification as well as Ministry of Interior, Government of Pakistan and Provincial Governments for vetting of antecedents. On receipt of clearance from these authorities, the duly vetted and verified candidates are inducted in SSG work force after successful completion of training courses.</p>

<p>Comprehensive personal data of candidates is collected and stored in database along with photographs. Our database has complete up-to-date details of black-listed security personnel on industry level and is capable of detecting/checking enrollment of these individuals through scanning of fingerprints, NIC # and personal data. The current strength of our company consists of over 2800 security personnel.</p>
', 3, 2, N'8529870356serviceimages.jpg', N'Procurement Manpower', N'Procurement Manpower', N'Procurement Manpower')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (17, N'Safety & Emergency Plan', N'<p><strong>01.</strong>&nbsp;All guards must use protective clothing and equipment provided to them&nbsp;during performance of their official security duties.</p>

<p><strong>02.</strong>&nbsp;All guards using weapons during the provision of security services should&nbsp;be familiar with the safety locks and procedures of safety locks.</p>

<p><strong>03.</strong>&nbsp;All guards performing duties in teams should always have an eye contact&nbsp;with each other for the purposes of back up and support to each other in<br />
case of an emergency.</p>

<p><strong>04.</strong>&nbsp;All guards must report on hourly basis to the OPS Room through VHF-FM communication, if provided or through telephone.</p>

<p><strong>05.</strong>&nbsp;While traveling in vehicles, the guards and other staff must ensure that&nbsp;they are wearing seat belts and the weapon is pointed downwards.</p>

<p><strong>06.</strong>&nbsp;All guards must always ensure that protective clothing and equipment is&nbsp;properly maintained and kept safe.</p>

<p><strong>07.</strong>&nbsp;All drivers must ensure that the vehicles are not driven at more than&nbsp;seventy-five kilometers per hour on highways and forty kilometers per&nbsp;hour on normal road.</p>

<p><strong>08.</strong>&nbsp;In case of any emergency or threat, the guards must alert by raising alarm&nbsp;by use of rotary alarms placed in the client&rsquo;s premises or whistles or any&nbsp;other available means to enable other security personnel and individuals&nbsp;present in the area to come to their help and assistance.</p>

<p><strong>09.</strong>&nbsp;No smoking is allowed in the areas provided or earmarked by the client&nbsp;and carrying &lsquo;strike anywhere matches&rsquo; is totally prohibited.</p>

<p><strong>10.</strong>&nbsp;Fire of any kind is not allowed in the sensitive areas and covered office&nbsp;buildings.</p>

<p><strong>11.</strong>&nbsp;All personnel dealing with generators and electrical fittings should always&nbsp;use protective gloves.</p>

<p><strong>12.</strong>&nbsp;All guards must ensure that fire extinguishers and hydrants are always&nbsp;kept clear of any kind of interference and these are in operable condition.&nbsp;In case of any unserviceable equipment, the security staff must&nbsp;immediately report to their concerned SSG office for their servicing or&nbsp;replacement.</p>

<p><strong>13.</strong>&nbsp;All guards performing duties in oil fields or open areas under direct&nbsp;sunlight must ensure maximum intake of water including ORS for&nbsp;maintenance of adequate level of liquid and salts in their bodies lost&nbsp;during heavy perspiration.</p>

<p><strong>14.</strong>&nbsp;Any health problem or dis-order should immediately be brought into the knowledge of the senior security staff or Medic for proper treatment.</p>

<p><strong>15.</strong>&nbsp;In case of any accident, first aid should be immediately provided to the&nbsp;injured and rushed to nominated or nearest medical facility for medical&nbsp;treatment.</p>

<p><strong>16.</strong>&nbsp;No guards shall point loaded or unloaded weapons towards an individual&nbsp;at any time, except in emergencies when weapon is required to be pointed&nbsp;towards hostile or criminal elements.</p>

<p><strong>17.</strong>&nbsp;In case of a gunshot to a security guard, a group of security guards and&nbsp;personnel shall endeavor their best to attend to the injured at their earliest<br />
and provide first aid and use all kind of vehicles at their disposal to&nbsp;transfer the injured to the nearest medical facility for medical treatment.&nbsp;The other group of security guards may engage the criminals or offenders&nbsp;and provide cover for the removal and transfer of the injured.</p>

<p><strong>18.</strong>&nbsp;The security guards shall immediately inform the concerned SSG office in&nbsp;case of an emergency of above nature or other for immediate backup&nbsp;support from SSG office and other measures.</p>

<p><strong>19.</strong>&nbsp;The security guards shall also immediately inform the client and&nbsp;concerned police and district administration about any emergency and&nbsp;expected trouble for their information and precautionary steps to be taken<br />
by them.</p>

<p><strong>20.</strong>&nbsp;Any individual tussles or quarrels of security staff should be immediately brought into the knowledge of the security supervisors or senior&nbsp; management by the guards themselves involved in the incident or other&nbsp;security staff in knowledge of the same for immediate rectification of the issue or other disciplinary actions to be taken, whichever is required.</p>
', 3, 3, N'8529870356serviceimages.jpg', N'Safety & Emergency Plan', N'Safety & Emergency Plan', N'Safety & Emergency Plan')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (18, N'Standard Equipment', N'<p>Superior Security Guards (Pvt.) Limited provides a range of standard security equipment designed to enhance the safety and security of your premises. Our standard equipment offerings include reliable and industry-tested solutions that are essential for maintaining a secure environment. Whether you are securing a residential property, commercial facility, or industrial site, our equipment is designed to meet your security needs effectively.</p>

<p><strong>1. CCTV Surveillance Systems:</strong></p>

<ul>
	<li><strong>Cameras:</strong> High-definition CCTV cameras for indoor and outdoor surveillance, capturing clear video footage and providing real-time monitoring capabilities.</li>
	<li><strong>Recording Systems:</strong> Digital video recorders (DVRs) or network video recorders (NVRs) to store and manage recorded footage, ensuring comprehensive coverage and evidence retrieval.</li>
	<li><strong>Monitoring Stations:</strong> Centralized monitoring stations equipped with monitors and software for monitoring multiple camera feeds simultaneously.</li>
</ul>

<p><strong>2. Access Control Systems:</strong></p>

<ul>
	<li><strong>Card Readers:</strong> Proximity card readers and smart card readers for controlled access to entry points, integrated with access control software for user management.</li>
	<li><strong>Biometric Readers:</strong> Fingerprint scanners, facial recognition systems, and iris scanners for secure biometric authentication and access control.</li>
	<li><strong>Keypads:</strong> Standalone and networked keypads with PIN entry for access control in various environments.</li>
</ul>

<p><strong>3. Intrusion Detection Systems:</strong></p>

<ul>
	<li><strong>Motion Sensors:</strong> Passive infrared (PIR) motion sensors and dual technology sensors to detect unauthorized movement and trigger alarms.</li>
	<li><strong>Door and Window Contacts:</strong> Magnetic contacts for doors and windows to detect unauthorized entry attempts.</li>
	<li><strong>Glass Break Detectors:</strong> Acoustic sensors to detect the sound frequency of breaking glass, signaling potential intrusion.</li>
</ul>

<p><strong>4. Alarm Systems:</strong></p>

<ul>
	<li><strong>Intrusion Alarms:</strong> Electronic alarms triggered by unauthorized access attempts, including sirens, strobe lights, and silent alarms for discreet alerts.</li>
	<li><strong>Fire Alarms:</strong> Smoke detectors, heat detectors, and carbon monoxide detectors to detect fire hazards and emit audible alerts for evacuation.</li>
	<li><strong>Panic Alarms:</strong> Emergency panic buttons and personal alarm systems for immediate alerting during security threats or medical emergencies.</li>
</ul>

<p><strong>5. Perimeter Security Solutions:</strong></p>

<ul>
	<li><strong>Fencing and Barriers:</strong> Physical barriers such as fences, gates, bollards, and barriers to restrict access and enhance perimeter security.</li>
	<li><strong>Security Lighting:</strong> Outdoor lighting solutions, including floodlights and motion-activated lights, to illuminate vulnerable areas and deter intruders.</li>
</ul>

<p><strong>6. Communication Systems:</strong></p>

<ul>
	<li><strong>Intercom Systems:</strong> Two-way audio communication systems for secure visitor verification and communication between security personnel and individuals at entry points.</li>
	<li><strong>Radio Communication:</strong> Two-way radios and wireless communication devices for instant communication and coordination among security teams.</li>
</ul>

<p><strong>7. Environmental Monitoring Devices:</strong></p>

<ul>
	<li><strong>Temperature and Humidity Sensors:</strong> Sensors to monitor environmental conditions and ensure optimal storage conditions for sensitive equipment and materials.</li>
	<li><strong>Water Leak Detectors:</strong> Sensors to detect water leaks and flooding, triggering alerts to prevent water damage and maintain safety.</li>
</ul>

<p><strong>8. Emergency Response Equipment:</strong></p>

<ul>
	<li><strong>First Aid Kits:</strong> Comprehensive first aid kits equipped with essential supplies for providing immediate medical assistance during emergencies.</li>
	<li><strong>Emergency Lighting:</strong> Battery-operated emergency lights and exit signs to guide occupants to safety during power outages or emergencies.</li>
</ul>

<p><strong>9. Personal Protective Equipment (PPE):</strong></p>

<ul>
	<li><strong>Security Uniforms:</strong> Uniforms and apparel for security personnel, including vests, hats, and badges for identification and professional appearance.</li>
	<li><strong>Safety Gear:</strong> Protective gear such as helmets, gloves, and safety goggles for personnel involved in high-risk security operations.</li>
</ul>

<p><strong>10. Training and Awareness Materials:</strong></p>

<ul>
	<li><strong>Training Manuals:</strong> Educational materials and manuals for security training programs, covering topics such as emergency response procedures and security best practices.</li>
	<li><strong>Awareness Posters:</strong> Visual aids and posters to promote security awareness among employees and visitors, emphasizing safety protocols and reporting procedures.</li>
</ul>

<p><strong>Commitment to Quality and Reliability:</strong></p>

<p>At Superior Security Guards (Pvt.) Limited, we prioritize quality, reliability, and innovation in our standard security equipment offerings. We partner with leading manufacturers and suppliers to ensure that our equipment meets industry standards and exceeds client expectations. Our comprehensive solutions are tailored to enhance the security infrastructure of diverse environments, providing peace of mind and protection for our clients.</p>
', 3, 4, N'8529870356serviceimages.jpg', N'Standard Equipment', N'Standard Equipment', N'Standard Equipment')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (19, N'Communication Network', N'<p>SSG operation rooms work round the clock 365 days with ample telephone lines and is in constant touch with security staff operating at client&rsquo;s premises, vigilance/mobile patrols, vigilance officers, guard force commanders through telephones and our dedicated wireless communication network for monitoring purposes. This network enables our operation rooms to immediately cater for the requirements of clients in respect of any deficiencies and also helps in provision of back-up support in case of emergencies. This network also facilitates us to immediately acquire other emergency support from Police, Fire Brigade, Bomb Disposal Squad and Ambulance Services.</p>
', 3, 5, N'8529870356serviceimages.jpg', N'Communication Network', N'Communication Network', N'Communication Network')
GO
INSERT [dbo].[ServicesCategory] ([Id], [Title], [Description], [ParentId], [SNO], [ImageURL], [PageTitle], [PageKeyWords], [PageDescription]) VALUES (20, N'Inventory', N'<h3><strong>Vehicles:</strong></h3>

<ul>
	<li><strong>Mitsubishi 2X4 Pick Up</strong>

	<ul>
		<li>Type: 2X4 Pick Up</li>
		<li>Brand: Mitsubishi</li>
		<li>Make:</li>
		<li>Other Details: Reg. # KF-5660</li>
	</ul>
	</li>
	<li><strong>Mitsubishi 2X4 Pick Up</strong>
	<ul>
		<li>Type: 2X4 Pick Up</li>
		<li>Brand: Mitsubishi</li>
		<li>Make:</li>
		<li>Other Details: Reg. # KF-5661</li>
	</ul>
	</li>
	<li><strong>Suzuki Pick Up</strong>
	<ul>
		<li>Type: Pick Up</li>
		<li>Brand: Suzuki</li>
		<li>Make:</li>
		<li>Other Details: Reg. # CJ-0327</li>
	</ul>
	</li>
	<li><strong>Suzuki Pick Up</strong>
	<ul>
		<li>Type: Pick Up</li>
		<li>Brand: Suzuki</li>
		<li>Make:</li>
		<li>Other Details: Reg. # CJ-0328</li>
	</ul>
	</li>
	<li><strong>Suzuki Pick Up</strong>
	<ul>
		<li>Type: Pick Up</li>
		<li>Brand: Suzuki</li>
		<li>Make:</li>
		<li>Other Details: Reg. # CJ-0329</li>
	</ul>
	</li>
	<li><strong>Toyota Corolla</strong>
	<ul>
		<li>Type: Car</li>
		<li>Brand: Toyota</li>
		<li>Make: Corolla</li>
		<li>Other Details: Reg. # V-9685</li>
	</ul>
	</li>
	<li><strong>Suzuki Margala</strong>
	<ul>
		<li>Type: Car</li>
		<li>Brand: Suzuki</li>
		<li>Make: Margala</li>
		<li>Other Details: Reg. # ABJ-992</li>
	</ul>
	</li>
	<li><strong>Honda Civic</strong>
	<ul>
		<li>Type: Car</li>
		<li>Brand: Honda</li>
		<li>Make: Civic</li>
		<li>Other Details: Reg. # ABN-467</li>
	</ul>
	</li>
	<li><strong>Hyundai Shahzore 2X4 Pick Up</strong>
	<ul>
		<li>Type: 2X4 Pick Up</li>
		<li>Brand: Hyundai</li>
		<li>Make: Shahzore</li>
		<li>Other Details: Reg. # KH-4269</li>
	</ul>
	</li>
	<li><strong>Hyundai Shahzore 2X4 Pick Up</strong>
	<ul>
		<li>Type: 2X4 Pick Up</li>
		<li>Brand: Hyundai</li>
		<li>Make: Shahzore</li>
		<li>Other Details: Reg. # KH-4270</li>
	</ul>
	</li>
	<li><strong>Suzuki Bolan</strong>
	<ul>
		<li>Type:</li>
		<li>Brand: Suzuki</li>
		<li>Make: Bolan</li>
		<li>Other Details: Reg. # CK-8376</li>
	</ul>
	</li>
	<li><strong>Suzuki Khyber</strong>
	<ul>
		<li>Type: Car</li>
		<li>Brand: Suzuki</li>
		<li>Make: Khyber</li>
		<li>Other Details: Reg. # ACS-406</li>
	</ul>
	</li>
	<li><strong>Ford Econoline Cash Carrying Armored Van</strong>
	<ul>
		<li>Type: Cash Carrying Armored Van</li>
		<li>Brand: Ford Econoline</li>
		<li>Make:</li>
		<li>Other Details: Reg. # JX-6244</li>
	</ul>
	</li>
	<li><strong>Ford Econoline Cash Carrying Armored Van</strong>
	<ul>
		<li>Type: Cash Carrying Armored Van</li>
		<li>Brand: Ford Econoline</li>
		<li>Make:</li>
		<li>Other Details: Reg. # JX-6245</li>
	</ul>
	</li>
	<li><strong>Honda CD-70 Motorcycle</strong>
	<ul>
		<li>Type: Motorcycle</li>
		<li>Brand: Honda</li>
		<li>Make: CD-70</li>
		<li>Other Details: Reg. # KCB 1171</li>
	</ul>
	</li>
	<li><strong>Honda CD-70 Motorcycle</strong>
	<ul>
		<li>Type: Motorcycle</li>
		<li>Brand: Honda</li>
		<li>Make: CD-70</li>
		<li>Other Details: Reg. # KAN 470</li>
	</ul>
	</li>
	<li><strong>Yamaha YB 100 Excellence Motorcycles</strong>
	<ul>
		<li>Type: Excellence Motorcycles</li>
		<li>Brand: Yamaha</li>
		<li>Make: YB 100</li>
		<li>Other Details: Reg. # KAP-5921, Reg. # KAP-5922</li>
	</ul>
	</li>
</ul>

<p><strong>Metal Detectors:</strong></p>

<ul>
	<li><strong>Garret Handheld</strong>

	<ul>
		<li>Type: Handheld</li>
		<li>Brand: Garret</li>
		<li>Make:</li>
		<li>Other Details: 58 units</li>
	</ul>
	</li>
</ul>

<p><strong>Security Mirrors:</strong></p>

<ul>
	<li><strong>Security 1 Undercarriage</strong>

	<ul>
		<li>Type: Undercarriage</li>
		<li>Brand: Security 1</li>
		<li>Make:</li>
		<li>Other Details: 30 units</li>
	</ul>
	</li>
</ul>

<p><strong>Communication Equipment:</strong></p>

<ul>
	<li><strong>Motorola Fixed</strong>

	<ul>
		<li>Type: Fixed</li>
		<li>Brand: Motorola</li>
		<li>Make:</li>
		<li>Other Details: 08 units</li>
	</ul>
	</li>
	<li><strong>Motorola Mobile</strong>
	<ul>
		<li>Type: Mobile</li>
		<li>Brand: Motorola</li>
		<li>Make:</li>
		<li>Other Details: 23 units</li>
	</ul>
	</li>
	<li><strong>Motorola Handheld</strong>
	<ul>
		<li>Type: Handheld</li>
		<li>Brand: Motorola</li>
		<li>Make:</li>
		<li>Other Details: 46 units</li>
	</ul>
	</li>
</ul>

<p><strong>Weapons:</strong></p>

<ul>
	<li><strong>Branded Shotguns</strong>

	<ul>
		<li>Type: Shotguns</li>
		<li>Brand: Branded</li>
		<li>Make:</li>
		<li>Other Details: 884 units</li>
	</ul>
	</li>
	<li><strong>Branded Rifles</strong>
	<ul>
		<li>Type: Rifles</li>
		<li>Brand: Branded</li>
		<li>Make:</li>
		<li>Other Details: 140 units</li>
	</ul>
	</li>
	<li><strong>Branded Rev/ Pistols</strong>
	<ul>
		<li>Type: Rev/ Pistols</li>
		<li>Brand: Branded</li>
		<li>Make:</li>
		<li>Other Details: 174 units</li>
	</ul>
	</li>
</ul>

<p>This detailed inventory ensures that Superior Security Guards (Pvt.) Limited is equipped with a diverse range of vehicles, equipment, and weapons necessary to maintain robust security measures across various operational environments.</p>
', 3, 3, N'8529870356serviceimages.jpg', N'Inventory', N'Inventory', N'Inventory')
GO
SET IDENTITY_INSERT [dbo].[ServicesCategory] OFF
GO
