from reportlab.pdfgen.canvas import Canvas
from reportlab.pdfbase import pdfmetrics as fm
from reportlab.pdfbase.ttfonts import TTFont
from pathlib import Path
from reportlab.lib.utils import simpleSplit
for name,file in [('R','segoeui'),('B','segoeuib'),('C','consola')]:
 fm.registerFont(TTFont(name,'C:/Windows/Fonts/'+file+'.ttf'))
out=Path('output/pdf/PayPocket-Data-Structures.pdf')
out.parent.mkdir(parents=True,exist_ok=True)
c=Canvas(str(out),pagesize=(595,842));c.setTitle('PayPocket | Data structures in EMini-Wallet');c.setAuthor('EMini-Wallet project guide')
ink='#102B43';teal='#006E66';gray='#435E70';light='#E6F5F1';blue='#EDF3F9';gold='#FFCA74'
def box(x,y,w,h,color,r=9):
 c.setFillColor(color);c.roundRect(x,842-y-h,w,h,r,fill=1,stroke=0)
def t(x,y,s,size=12,f='R',color=ink,align='left',width=None):
 if width and fm.stringWidth(s,f,size)>width:print('wide',p,s)
 c.setFillColor(color);c.setFont(f,size);getattr(c,{'left':'drawString','mid':'drawCentredString','right':'drawRightString'}[align])(x,842-y,s)
def para(x,y,s,w=505,size=12,lead=17,f='R',color=ink):
 for l in simpleSplit(s,f,size,w):
  t(x,y,l,size,f,color);y+=lead
 return y
def head(i,tag,title,sub):
 global p
 p=i;c.bookmarkPage('p'+str(i));c.addOutlineEntry(title,'p'+str(i))
 box(0,0,595,7,teal,0);t(44,40,'PAYPOCKET    /    EMini-Wallet',10,'B',teal);t(551,40,tag.upper(),10,'B',gray,'right')
 t(43,90,title,26,'B',ink,width=510)
 assert para(45,119,sub,505,13,18,'R',gray)<=165
 box(44,792,507,1,'#D0DEE3',0);t(44,814,'C#   /   DATA STRUCTURES                                    PRESENTATION GUIDE',9,'B',gray);t(551,814,f'{i:02}   /   09',10,'B',teal,'right')
def row(y,a,b,h=58):
 t(46,y,a,12,'B',teal,width=150);end=para(208,y,b,340,11.6,16)
 if end-y>h:print('tall',p,a,end-y)
def say(s):
 box(44,680,507,94,light);t(60,703,'SAY IT ALOUD',10,'B',teal)
 assert para(60,726,s,475,12.3,17)<=780
def page(i,tag,title,sub,tiles,caption,src,code,rows,speech):
 head(i,tag,title,sub)
 w=(507-16)/3
 for j,(k,v) in enumerate(tiles):
  x=44+j*(w+8);box(x,168,w,68,light if j==0 else blue);t(x+w/2,192,k,10,'B',teal,'mid',w-6);t(x+w/2,218,v,12 if len(v)>19 else 14,'B',ink,'mid',w-6)
 t(44,258,caption,10.6,'R',gray,width=509)
 box(44,279,507,121,ink);t(59,301,src,10,'B',gold,width=478)
 for j,l in enumerate(code.split('|')):t(59,325+18*j,l,10.6,'C','#FFFFFF',width=478)
 for j,(a,b) in enumerate(rows):row(434+j*62,a,b)
 say(speech);c.showPage()
head(1,'Opening notes','Data structures in PayPocket','How a C# wallet app stores, finds and groups information. Use these pages as speaker notes or open the matching files during a live demo.')
box(44,169,507,101,ink)
t(60,194,'OPENING SCRIPT',10,'B',gold)
para(60,218,'“When I open My Wallet, I need an ordered list. When I open Cards, I need to find a wallet by ID. The data is the same, but the question changes, so I use different structures.”',473,13,18,'R','#FFFFFF')
for j,(a,b) in enumerate([
('02    List<T>','Show wallets in order and search the history.'),
('03    Array','Pick one of four preset card limits by position.'),
('04    Queue<T>','Deliver notifications in the order they arrive.'),
('05    Dictionary','Find one wallet by its unique ID.'),
('06    ILookup','Group many transactions under one date.'),
('07    Records & tuples','Describe one item or pair related values.'),
('08    Supporting uses','Count unique references and display controls.'),
('09    Practice','Compare costs and rehearse likely questions.')]):
 y=307+j*44;row(y,a,b,34);c.linkRect('', 'p'+str(j+2),(44,842-y-14,550,842-y+16),relative=0,thickness=0)
t(45,676,'HOW TO READ THE EXAMPLES',10,'B',teal)
para(45,700,'Select a topic above to jump to it. Code excerpts use the working tree based on cbf85a5. File names refer to EMini-Wallet/ unless a different folder is shown. Examples use illustrative values. O(1) means the work stays roughly constant. O(n) means that twice as many items can take about twice as much work.',500,11.8,17,'R',gray)
c.showPage()
page(2,'Ordered collection','List<T>  /  Wallets and history','A list keeps items in order and grows as rows arrive. The T tells C# which type of item belongs in the list, such as Wallet or ActivityRow.',
[('INDEX 0','Main'),('INDEX 1','Holiday'),('INDEX 2','Travel')],'Stored order above. The page displays Main first, then Travel and Holiday as extra tiles.',
'MyWalletFrm.cs     /     lines 8, 62 and 67     /     selected lines',
'private List<Wallet> wallets = new();|var main = wallets[0];|foreach (var wallet in wallets.Skip(1).Reverse())',
[('Where it starts','WalletStore.cs, lines 53-59 and 118-121. SQL orders active wallets by ID. Read<T> appends each mapped row to a list.'),
('Why order matters','MyWalletFrm.cs, lines 55-71. Index 0 stays in the main panel. Skip(1).Reverse() displays the rest newest first without changing the original list.'),
('Another use','History.cs, lines 116-117 and 145-159. Filter scans the activity rows and adds matching ones to the grid. AlertsList.cs, lines 13 and 29, also uses a list.'),
('Cost','Index access is O(1). Appending is amortized O(1). Scanning n rows is O(n) for fixed-size fields. Storing those rows takes O(n) space.')],
'“SQL gives me the wallets in ID order. A list keeps that order, so I can show the first wallet separately and reverse only the remaining ones for display.”')
page(3,'Fixed length','Arrays  /  Card limit choices','An array stores a fixed number of elements of the same type. Positions start at zero. The card form uses each menu position to retrieve a decimal amount.',
[('MENU INDEX 0','10'),('MENU INDEX 1','20'),('MENU INDEX 2','50')],'The fourth choice is 100 at index 3. Selecting the third choice returns limits[2], which is 50.',
'Createcard.cs     /     lines 6 and 30-31     /     selected lines',
'private readonly decimal[] limits = { 10, 20, 50, 100 };|internal int Issue(WalletStore store) => store.Issue(WalletUI.Pick(Wallet_cbo, wallets),|    txtHolderName.Text, cmbCardType.Text, limits[DailyLimit_cbo.SelectedIndex]);'.replace('internal int Issue(WalletStore store) => store.Issue(WalletUI.Pick(Wallet_cbo, wallets),','// Inside Issue, the selected amount comes from').replace('    txtHolderName.Text, cmbCardType.Text, limits[DailyLimit_cbo.SelectedIndex]);','limits[DailyLimit_cbo.SelectedIndex]'),
[('Why an array?','The form has four preset values. Createcard.cs, lines 17-18, fills menu choices in a known order. The selected index identifies the corresponding number.'),
('Chart arrays','Dashboard.cs, lines 138-142. ToArray() creates dates, day labels, income and spending arrays. Index i in each array refers to the same day.'),
('Other element types','WalletStore.cs, lines 62-63, uses byte arrays for PIN derivation. History.cs, lines 123-124, supplies string arrays for type and status choices.'),
('Cost and limits','Reading by index is O(1). Building an array of n values takes O(n) time and space. readonly prevents replacing this field, but elements can still change.')],
'“I use an array because the menu has a fixed set of limits. The third choice is at index two. I use a list for wallets because the number of wallets can grow.”')
page(4,'First in, first out','Queue<T>  /  Notifications','A queue adds an item at the back and removes the oldest item from the front. This rule is called FIFO, short for first in, first out.',
[('FRONT  /  FIRST OUT','Deposit 125.25'),('NEXT','Transfer 25.25'),('BACK  /  LAST IN','Withdraw 10.00')],'Example in USD. After one dequeue, Transfer becomes the front and two notices remain.',
'WalletStore.cs     /     lines 28-31 and 158     /     selected lines',
'private readonly Queue<TransactionNotice> notifications = new();|internal TransactionNotice? NextNotification() =>|    notifications.TryDequeue(out var notice) ? notice : null;|notifications.Enqueue(notice);',
[('Add a notice','WalletStore.cs, lines 152-158. An opening deposit or successful Move adds a notice to the initiating session. The money operation has already run.'),
('Read a notice','WalletUI.cs, lines 90-94. The loop displays each notice once. TryDequeue returns false when empty, and NextNotification then returns null.'),
('Show the proof','Checks/Program.cs, lines 65-70 and 114. The checks verify session isolation, FIFO order, an empty queue after reading and no notice for a failed withdrawal.'),
('Cost','Enqueue is amortized O(1). Dequeue is O(1). Draining n notices is O(n). The queue holds only unread notices for this session.')],
'“I queue confirmations after operations succeed. The oldest confirmation appears first. Once it has been read, the queue removes it. The transaction history stays in SQL Server.”')
page(5,'One key, one value','Dictionary  /  Card links','A Dictionary<int, Wallet> associates each unique integer wallet ID with one Wallet record. Several cards can use the same ID.',
[('CARD','Travel card'),('KEY  /  WalletId','42'),('VALUE  /  Wallet','Holiday (KHR)')],'The card carries ID 42. Looking up key 42 returns the Holiday wallet, even if it is first in the list.',
'CardFrm.cs     /     lines 58-60 and 72     /     selected lines',
'Dictionary<int, Wallet> walletsById = wallets.ToDictionary(w => w.Id);|var card = cards[0];|var wallet = walletsById.GetValueOrDefault(card.WalletId);|tile.Bind(extra, walletsById.GetValueOrDefault(extra.WalletId), Change);',
[('Why use the ID?','A list index describes a position. A wallet ID identifies a database row. Reordering the list can change positions while the ID stays the same.'),
('Missing or repeated','Line 62 displays “Wallet unavailable” if no value is found. ToDictionary requires unique keys. Two cards can reference one wallet because the keys come from wallets.'),
('What it saves','For 20 wallets and 100 cards, a repeated scan could check up to 2,000 wallet IDs. With the dictionary, build 20 entries and request 100 lookups.'),
('Cost','For w wallets and c cards, building and matching takes O(w + c) expected time and O(w) extra space. A single lookup is O(1) on average.')],
'“Each card knows its wallet ID. I build the dictionary once during the refresh, then use the ID to find the correct wallet for each card, even if I change the display order.”')
page(6,'One key, many values','ILookup  /  Daily chart totals','ToLookup groups rows that share a key. Dashboard uses the local calendar date as the key, so transactions at different times can belong to the same day.',
[('MON  /  3 ROWS','+50, -12, +10'),('TUE  /  1 ROW','-8'),('WED  /  0 ROWS','Empty group')],'Monday plots 60 income and 12 spending. Wednesday plots zero for both series.',
'Dashboard.cs     /     lines 138-142     /     expressions from the chart',
'var posted = rows.Where(r => r.Posted).ToLookup(r => r.Date.Date);|// For each date d, the chart computes these two values|posted[d].Where(r => r.Delta > 0).Sum(r => r.Delta)|-posted[d].Where(r => r.Delta < 0).Sum(r => r.Delta)',
[('Choose the rows','Dashboard.cs, lines 62-64, filters by currency. WalletStore.cs, lines 14-18, defines Posted as completed or successful activity.'),
('Group by day','r.Date.Date takes the date portion of the timestamp. All Monday rows share one key for that specific Monday. An absent date yields an empty sequence.'),
('Explain the chart','The chart sums positive changes and negates the sum of negative changes. An incoming transfer counts as income here. The monthly deposit figure counts deposits only.'),
('Cost','Grouping n rows takes expected O(n) time and up to O(n) space. Finding a date group is O(1) on average. Summing its k rows still takes O(k).')],
'“A wallet ID should identify one wallet. A date can have many transactions. That is why I use a dictionary for cards and a lookup for the chart.”')
page(7,'Shapes of individual items','Records and tuples','Collections hold items. A record describes one named item with related fields. A tuple keeps a small group of values together, often for one local task.',
[('TYPE','TransactionNotice'),('FIELDS','Type, Amount, Currency'),('EXAMPLE','Deposit, 50, USD')],'A Queue<TransactionNotice> holds many notices. Each notice describes one completed action.',
'WalletStore.cs     /     lines 23, 45-48 and 100     /     selected excerpts',
'internal record TransactionNotice(string Type, decimal Amount, string Currency);|// Parameter pairs in Query|params (string Key, object? Value)[] args|var rows = new List<(Account User,string Hash)>();',
[('Named records','WalletStore.cs, lines 9-23. Account identifies the user. Wallet holds a balance. ActivityRow describes history. Card stores settings. TransactionNotice carries a message.'),
('Value comparison','MyWalletFrm.cs, line 57. SequenceEqual compares wallets in order. Separate Wallet records with matching fields compare equal, so the page can skip a redraw.'),
('Named tuples','Query loops over (key, value) pairs to bind SQL parameters. Login temporarily pairs an Account with its stored hash. The hash stays outside the Account record.'),
('Cost','Reading a field is O(1). Comparing two lists of n fixed-size records can take O(n). Text comparisons also depend on the amount of text examined.')],
'“A Wallet record describes one wallet. A List<Wallet> holds several. A tuple is convenient when I only need two related values together inside a method.”')
page(8,'Supporting structures','Unique values and UI collections','Two supporting examples help explain what happens between a database query and the screen. One counts unique references. The other organizes visible controls.',
[('PENDING REFERENCES','A, A, B'),('AFTER Distinct()','A, B'),('DISPLAYED COUNT','2')],'Two wallet rows can share a transfer reference. Counting unique references avoids double counting.',
'Dashboard.cs     /     lines 71-72         MyWalletFrm.cs     /     line 71',
'// After filtering for pending rows|.Select(r => r.Reference).Distinct().Count().ToString();|// Add a wallet tile to its parent panel|flowWallets.Controls.Add(tile);',
[('Set behavior','Distinct() is a LINQ operation that keeps unique values. The app does not declare its own HashSet<T> here. For n references and u unique ones, expect O(n) time and O(u) space.'),
('Control hierarchy','MyWalletFrm.cs, lines 67-71, and CardFrm.cs, lines 69-73. Each panel owns child tiles. Each tile contains controls such as labels, forming a tree.'),
('Grid rows','History.cs, lines 145-159. Filter clears the grid and adds matching display rows. The original List<ActivityRow> remains available for the next search.'),
('Do these count?','Describe the first five collections as your main examples. Distinct is an operation. Controls and Rows are collections supplied by Windows Forms.')],
'“If a pending transfer appears twice with the same reference, I count it once. When I filter the screen, I rebuild the visible rows while keeping the original activity list.”')
head(9,'Rehearsal','Questions to practice','Start with the user action, point to one line of code, then explain the benefit and the cost. Use the examples below to practice without reading a script.')
for j,(a,b) in enumerate([
('Why a list?','Users can add wallets. List<T> grows and preserves order. Reading wallets[0] is O(1), but searching by name is O(n).'),
('Why an array?','The four preset limits are known in advance. Index 2 gives 50. A user selecting the third menu entry sees that amount.'),
('Why a queue?','FIFO preserves the order of confirmations. A stack would show the newest one first. This app uses a queue here.'),
('Why a dictionary?','A card stores a wallet ID. A dictionary finds its wallet in O(1) average time after the index has been built.'),
('Why a lookup?','Many transactions can occur on one day. A lookup returns the whole group. Adding the amounts takes time proportional to the group size.'),
('What survives logout?','SQL Server keeps the saved wallets, cards and transactions. The next login creates a fresh store with a new notification queue.'),
('What is amortized?','Most appends are cheap. Occasionally the backing array grows and items are copied. Across many appends, the average cost per append stays O(1).')]):
 row(181+j*69,a,b,64)
say('“My rule is to choose the structure by the operation I need. I use positions for lists and arrays, arrival order for a queue, unique IDs for a dictionary and shared dates for a lookup.”')
c.showPage();c.save()
from pypdf import PdfReader
doc=PdfReader(out);print(len(doc.pages),out.resolve(),out.stat().st_size)
assert len(doc.pages)==9 and all(len(pg.extract_text())>750 for pg in doc.pages)

