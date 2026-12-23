# -*- coding: utf-8 -*-
import re, zipfile
from lxml import etree

DOCX = r"C:\Users\sarat\Desktop\LCT\SG2_AEWRAW\SG2 Deliverables\AEWRAW_SG2_V0.2.docx"
W = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"

z = zipfile.ZipFile(DOCX)
root = etree.fromstring(z.read("word/document.xml"))

def q(t):
    return W + t

paras = []
for p in root.findall(".//" + q("p")):
    # skip tables? include all
    style = ""
    pPr = p.find(q("pPr"))
    if pPr is not None:
        ps = pPr.find(q("pStyle"))
        if ps is not None:
            style = ps.get(q("val")) or ""
    texts = []
    courier_bits = []
    for r in p.findall(q("r")):
        rPr = r.find(q("rPr"))
        font = ""
        bold = False
        if rPr is not None:
            rf = rPr.find(q("rFonts"))
            if rf is not None:
                font = (rf.get(q("ascii")) or "") 
            b = rPr.find(q("b"))
            if b is not None and b.get(q("val")) not in ("0", "false"):
                bold = True
        t = "".join((x.text or "") for x in r.findall(q("t")))
        texts.append(t)
        if font.lower().startswith("courier"):
            courier_bits.append(t)
    text = "".join(texts).strip()
    if text:
        paras.append((style, text, "".join(courier_bits), p))

body_text = "\n".join(t for s,t,_,_ in paras)

patterns = {
    "indian_context": r"\b(rupee|lakh|crore|Mumbai|Delhi|Bengaluru|Bangalore|Chennai|Hyderabad|Kolkata|India|Indian|INR|₹|Diwali|namaste)\b",
    "etc": r"\betc\.?",
    "eg": r"\be\.g\.",
    "ie": r"\bi\.e\.",
    "upto": r"\bupto\b",
    "atleast": r"\batleast\b",
    "ampersand": r"&",
    "like_such": r"\blike\b",
    "double_click": r"double click",
    "right_click_space": r"right click",
    "dropdown_space": r"drop down",
    "dropdown_nospace": r"dropdown",
    "textbox": r"text\s?box",
    "checkbox": r"check\s?box",
    "internet_lower": r"\binternet\b",
    "web_lower": r"\bweb\b",
    "website": r"\bwebsite\b|\bweb site\b|\bwebpage\b|\bweb page\b",
    "refer_figure": r"[Rr]efer figure|[Rr]efer table",
    "above_below": r"\b(above|below)\b",
    "therefore_no_comma": r"\b(Therefore|Hence|Thus|However|Since)\b(?!,)",
    "comprise_of": r"comprise of",
    "but_and_because_start": r"(?:^|(?<=\n))(But|And|Because)\b",
    "the_following": r"\bThe following\b|\bthe following\b",
    "the_figure": r"\bThe figure\b|\bThe table\b|\bthe figure\b|\bthe table\b",
    "the_various": r"\bthe various\b",
    "the_different": r"\bthe different\b",
    "email_variants": r"e-mail|email|E-mail|Email",
    "enter_key": r"\bENTER\b",
    "every": r"\b[Ee]very\b",
    "click_on": r"click(?:ing|s|ed)? on",
    "banned": r"\b(needs|needing|needed|need to|will|once|wish|want|means|maybe|of course|please|may|might)\b",
    "need_word": r"\bneeds?\b",
    "none_above": r"[Nn]one of the above|[Aa]ll of the above|[Nn]one of above",
    "are_as_shown": r"are as shown",
    "upto2": r"\bup to\b|\bat least\b",
    "double_quotes": r'"[^"]+"',
    "gb": r"\d+(GB|MB|KB)",
    "sentence_start_figure": r"(?m)^(The )?[Ff]igure\b|^(The )?[Tt]able\b",
}

print("=== PARAGRAPH COUNT", len(paras))
print("=== PATTERN HITS ===")
for name, pat in patterns.items():
    hits = []
    for i,(s,t,c,_) in enumerate(paras,1):
        if re.search(pat, t, re.I if name in ("indian_context",) else 0):
            # show short
            m = re.search(pat, t, re.I if name=="indian_context" else 0)
            hits.append(f"  P{i} [{s}] …{t[max(0,m.start()-40):m.end()+40].replace(chr(10),' ')}…")
    if hits:
        print(f"\n## {name} ({len(hits)})")
        for h in hits[:40]:
            print(h)
        if len(hits) > 40:
            print(f"  … {len(hits)-40} more")

# sentence length
print("\n=== LONG SENTENCES (>30 words) ===")
nlong = 0
for i,(s,t,c,_) in enumerate(paras,1):
    if s in ("AEWRAWCodeSnippets",) or t.startswith("Code Snippet"):
        continue
    # skip if mostly code (courier heavy and has braces)
    parts = re.split(r'(?<=[.!?])\s+', t)
    for sent in parts:
        words = re.findall(r"[A-Za-z0-9']+", sent)
        if len(words) > 30 and s not in ("AEWRAWNumberedList",):
            # still report numbered if very long
            pass
        if len(words) > 30:
            nlong += 1
            if nlong <= 35:
                print(f"P{i} [{s}] ({len(words)}w) {sent[:180]}")
print("TOTAL LONG", nlong)

# headings
print("\n=== HEADINGS ===")
for i,(s,t,c,_) in enumerate(paras,1):
    if "Heading" in s or "Objective" in s:
        print(f"P{i} [{s}] {t}")

# figure/table mentions
print("\n=== FIG/TABLE REFS ===")
for i,(s,t,c,_) in enumerate(paras,1):
    if re.search(r"Figure|Table", t):
        if "Code Snippet" in t and "Figure" not in t and "Table" not in t:
            continue
        print(f"P{i} [{s}] {t[:200]}")

# courier punctuation in non-code prose
print("\n=== COURIER IN BODY (sample of paras with courier and prose punctuation) ===")
count = 0
for i,(s,t,c,_) in enumerate(paras,1):
    if c and s not in ("AEWRAWCodeSnippets",):
        # if courier run contains comma or period adjacent to normal words
        if re.search(r"[,.]", c):
            count += 1
print("paras with courier containing comma/period:", count)

# objectives periods
print("\n=== OBJECTIVES ===")
for i,(s,t,c,_) in enumerate(paras,1):
    if s == "AEWRAWBulletList" and i < 20:
        print(repr(t))

# spacing line values
print("\n=== LINE SPACING VALUES IN DOCUMENT ===")
from collections import Counter
ctr = Counter()
for sp in root.findall(".//" + q("spacing")):
    ctr[(sp.get(q("line")), sp.get(q("lineRule")), sp.get(q("before")), sp.get(q("after")))] += 1
for k,v in ctr.most_common():
    print(v, k)

# bold colon/period runs
print("\n=== BOLD PUNCT RUNS ===")
for i,p in enumerate(root.findall(".//" + q("p")),1):
    for r in p.findall(q("r")):
        rPr = r.find(q("rPr"))
        if rPr is None: continue
        b = rPr.find(q("b"))
        if b is None or b.get(q("val")) in ("0","false"): continue
        t = "".join((x.text or "") for x in r.findall(q("t")))
        if t.strip() in (".",":",",",";") or (t.endswith(":") and len(t)<80) or (t.endswith(".") and "Expected" in t):
            print(i, repr(t[:80]))
