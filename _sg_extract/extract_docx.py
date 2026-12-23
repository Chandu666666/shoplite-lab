# -*- coding: utf-8 -*-
"""Extract AEWRAW SG2 docx for editorial QA."""
import os
import zipfile
from lxml import etree

DOCX = r"C:\Users\sarat\Desktop\LCT\SG2_AEWRAW\SG2 Deliverables\AEWRAW_SG2_V0.2.docx"
OUT = r"C:\Labs\ShopLite\_sg_extract"

NS = {
    "w": "http://schemas.openxmlformats.org/wordprocessingml/2006/main",
    "r": "http://schemas.openxmlformats.org/officeDocument/2006/relationships",
    "a": "http://schemas.openxmlformats.org/drawingml/2006/main",
    "wp": "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing",
    "v": "urn:schemas-microsoft-com:vml",
    "pr": "http://schemas.openxmlformats.org/package/2006/relationships",
}

def q(tag):
    return "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}" + tag

def text_of(el):
    parts = []
    for t in el.iter(q("t")):
        parts.append(t.text or "")
    return "".join(parts)

def para_info(p):
    style = ""
    pPr = p.find(q("pPr"))
    if pPr is not None:
        ps = pPr.find(q("pStyle"))
        if ps is not None:
            style = ps.get(q("val")) or ""
    # numbering
    num = ""
    if pPr is not None:
        numPr = pPr.find(q("numPr"))
        if numPr is not None:
            ilvl = numPr.find(q("ilvl"))
            numId = numPr.find(q("numId"))
            lvl = ilvl.get(q("val")) if ilvl is not None else "?"
            nid = numId.get(q("val")) if numId is not None else "?"
            num = f"num={nid}/lvl={lvl}"
    # spacing
    spacing = ""
    if pPr is not None:
        sp = pPr.find(q("spacing"))
        if sp is not None:
            before = sp.get(q("before"))
            after = sp.get(q("after"))
            line = sp.get(q("line"))
            rule = sp.get(q("lineRule"))
            spacing = f"sp before={before} after={after} line={line} rule={rule}"
    # runs: fonts, bold, courier on punctuation
    runs = []
    fonts = set()
    courier_punct = []
    bold_period = []
    full = []
    for r in p.findall(q("r")):
        rPr = r.find(q("rPr"))
        font = ""
        bold = False
        sz = ""
        if rPr is not None:
            rf = rPr.find(q("rFonts"))
            if rf is not None:
                font = rf.get(q("ascii")) or rf.get(q("hAnsi")) or rf.get(q("cs")) or ""
            b = rPr.find(q("b"))
            if b is not None:
                val = b.get(q("val"))
                bold = val not in ("0", "false")
            szel = rPr.find(q("sz"))
            if szel is not None:
                sz = szel.get(q("val")) or ""
        t = "".join((t.text or "") for t in r.findall(q("t")))
        if not t and r.find(q("tab")) is not None:
            t = "\t"
        if not t and r.find(q("br")) is not None:
            t = "\n"
        if font:
            fonts.add(font)
        if font and "courier" in font.lower():
            if any(ch in t for ch in ",."):
                courier_punct.append(repr(t))
        # bold period/colon at end
        if bold and t.strip() in (".", ":", ",", ";", "!", "?"):
            bold_period.append(repr(t))
        if bold and t.endswith(".") and len(t) > 1:
            # period included in bold run
            bold_period.append("ENDDOT:" + repr(t[-20:]))
        if bold and t.endswith(":") and len(t) > 1:
            bold_period.append("ENDCOL:" + repr(t[-30:]))
        runs.append((bold, font, sz, t))
        full.append(t)
    text = "".join(full)
    # drawings
    drawings = []
    for d in p.iter("{http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing}docPr"):
        drawings.append(d.get("name") or d.get("descr") or "drawing")
    blips = []
    for blip in p.iter("{http://schemas.openxmlformats.org/drawingml/2006/main}blip"):
        rid = blip.get("{http://schemas.openxmlformats.org/officeDocument/2006/relationships}embed")
        blips.append(rid or "?")
    return {
        "style": style,
        "num": num,
        "spacing": spacing,
        "text": text,
        "fonts": fonts,
        "courier_punct": courier_punct,
        "bold_period": bold_period,
        "drawings": drawings,
        "blips": blips,
        "runs": runs,
    }

def dump_part(root, label, fh):
    fh.write(f"\n\n===== {label} =====\n")
    body = root.find(q("body"))
    if body is None:
        # header/footer
        paras = root.findall(".//" + q("p"))
        tbls = root.findall(".//" + q("tbl"))
    else:
        paras = list(body)
    idx = 0
    tcount = 0
    for child in (body if body is not None else root):
        tag = child.tag
        if tag == q("p"):
            idx += 1
            info = para_info(child)
            flags = []
            if info["fonts"]:
                flags.append("fonts=" + ",".join(sorted(info["fonts"])))
            if info["courier_punct"]:
                flags.append("COURIER_PUNCT=" + "|".join(info["courier_punct"]))
            if info["bold_period"]:
                flags.append("BOLD_PUNCT=" + "|".join(info["bold_period"]))
            if info["drawings"] or info["blips"]:
                flags.append("IMG " + ",".join(info["drawings"]) + " blips=" + ",".join(info["blips"]))
            meta = " | ".join(x for x in [info["style"], info["num"], info["spacing"]] if x)
            extra = (" || " + " ; ".join(flags)) if flags else ""
            fh.write(f"P{idx:04d} [{meta}]{extra}\n{info['text']}\n")
        elif tag == q("tbl"):
            tcount += 1
            fh.write(f"\n--- TABLE {tcount} ---\n")
            for ri, row in enumerate(child.findall(q("tr"))):
                cells = []
                for cell in row.findall(q("tc")):
                    cells.append(text_of(cell).replace("\n", " / "))
                fh.write(f"R{ri}: " + " | ".join(cells) + "\n")
            fh.write("--- END TABLE ---\n\n")
        elif tag == q("sectPr"):
            fh.write("\n[SECTION BREAK]\n")

def main():
    z = zipfile.ZipFile(DOCX)
    # rels
    rels = z.read("word/_rels/document.xml.rels")
    rroot = etree.fromstring(rels)
    ridmap = {}
    for rel in rroot:
        ridmap[rel.get("Id")] = rel.get("Target")
    with open(os.path.join(OUT, "rels.txt"), "w", encoding="utf-8") as f:
        for k, v in ridmap.items():
            f.write(f"{k} -> {v}\n")

    parts = ["word/document.xml", "word/header1.xml", "word/footer1.xml",
             "word/footnotes.xml", "word/endnotes.xml"]
    with open(os.path.join(OUT, "full.txt"), "w", encoding="utf-8") as fh:
        for part in parts:
            if part not in z.namelist():
                continue
            root = etree.fromstring(z.read(part))
            dump_part(root, part, fh)

    # styles of interest
    sroot = etree.fromstring(z.read("word/styles.xml"))
    with open(os.path.join(OUT, "styles.txt"), "w", encoding="utf-8") as f:
        for st in sroot.findall(q("style")):
            sid = st.get(q("styleId"))
            name_el = st.find(q("name"))
            name = name_el.get(q("val")) if name_el is not None else ""
            # basedOn, fonts, spacing
            based = st.find(q("basedOn"))
            based_v = based.get(q("val")) if based is not None else ""
            rPr = st.find(q("rPr"))
            font = ""
            if rPr is not None:
                rf = rPr.find(q("rFonts"))
                if rf is not None:
                    font = rf.get(q("ascii")) or ""
            pPr = st.find(q("pPr"))
            spinfo = ""
            if pPr is not None:
                sp = pPr.find(q("spacing"))
                if sp is not None:
                    spinfo = f"line={sp.get(q('line'))} rule={sp.get(q('lineRule'))} before={sp.get(q('before'))} after={sp.get(q('after'))}"
            if any(k in (name or "").lower() + (sid or "").lower() for k in
                   ["code", "heading", "normal", "caption", "list", "toc", "title", "objective", "bullet"]):
                f.write(f"{sid} | {name} | based={based_v} | font={font} | {spinfo}\n")

    # core props
    with open(os.path.join(OUT, "props.txt"), "w", encoding="utf-8") as f:
        f.write(z.read("docProps/core.xml").decode("utf-8", errors="replace"))
        f.write("\n\n")
        f.write(z.read("docProps/app.xml").decode("utf-8", errors="replace"))

    # image sizes
    from struct import unpack
    with open(os.path.join(OUT, "images.txt"), "w", encoding="utf-8") as f:
        for n in z.namelist():
            if not n.startswith("word/media/"):
                continue
            data = z.read(n)
            f.write(f"{n} bytes={len(data)}\n")
            if n.endswith(".png") and data[:8] == b"\x89PNG\r\n\x1a\n":
                # IHDR
                w, h = unpack(">II", data[16:24])
                f.write(f"  PNG {w}x{h}\n")

    print("done")

if __name__ == "__main__":
    main()
