"""Build matching accessible Word and RTF keyboard references from one source.

Run with the bundled workspace Python runtime. No office application is needed.
"""

from __future__ import annotations

from pathlib import Path
import re

from docx import Document
from docx.enum.style import WD_STYLE_TYPE
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor


WINDOWS = Path(__file__).resolve().parents[1]
SOURCE = WINDOWS / "Keyboard Shortcuts.txt"
OUTPUT = WINDOWS / "docs" / "SpeakTab Windows Keyboard Shortcuts.docx"
RTF_OUTPUT = WINDOWS / "docs" / "SpeakTab Windows Keyboard Shortcuts.rtf"


def set_bookmark(paragraph, name: str, ident: int) -> None:
    start = OxmlElement("w:bookmarkStart")
    start.set(qn("w:id"), str(ident))
    start.set(qn("w:name"), name)
    end = OxmlElement("w:bookmarkEnd")
    end.set(qn("w:id"), str(ident))
    paragraph._p.insert(0, start)
    paragraph._p.append(end)


def add_internal_link(paragraph, title: str, target: str) -> None:
    hyperlink = OxmlElement("w:hyperlink")
    hyperlink.set(qn("w:anchor"), target)
    hyperlink.set(qn("w:history"), "1")
    run = OxmlElement("w:r")
    props = OxmlElement("w:rPr")
    underline = OxmlElement("w:u")
    underline.set(qn("w:val"), "single")
    props.append(underline)
    run.append(props)
    txt = OxmlElement("w:t")
    txt.text = title
    run.append(txt)
    hyperlink.append(run)
    paragraph._p.append(hyperlink)


def add_page_number(paragraph) -> None:
    paragraph.add_run("Page ")
    field = OxmlElement("w:fldSimple")
    field.set(qn("w:instr"), "PAGE")
    paragraph._p.append(field)


def style_document(doc: Document) -> None:
    sec = doc.sections[0]
    sec.page_width = Inches(8.5)
    sec.page_height = Inches(11)
    sec.top_margin = Inches(0.7)
    sec.bottom_margin = Inches(0.65)
    sec.left_margin = Inches(0.8)
    sec.right_margin = Inches(0.8)

    normal = doc.styles["Normal"]
    normal.font.name = "Arial"
    normal.font.size = Pt(10.5)
    normal.font.color.rgb = RGBColor(0, 0, 0)
    normal.paragraph_format.space_after = Pt(3.4)
    normal.paragraph_format.line_spacing = 1.14

    title = doc.styles["Title"]
    title.font.name = "Arial"
    title.font.size = Pt(18)
    title.font.bold = True
    title.font.color.rgb = RGBColor(0, 0, 0)
    title.paragraph_format.space_after = Pt(4)
    title.paragraph_format.keep_with_next = True
    for border in list(title._element.xpath("./w:pPr/w:pBdr")):
        border.getparent().remove(border)

    for name, size, before, after in [
        ("Heading 1", 14, 15, 6),
        ("Heading 2", 11.5, 11, 4),
    ]:
        style = doc.styles[name]
        style.font.name = "Arial"
        style.font.size = Pt(size)
        style.font.bold = True
        style.font.color.rgb = RGBColor(0, 0, 0)
        style.paragraph_format.space_before = Pt(before)
        style.paragraph_format.space_after = Pt(after)
        style.paragraph_format.keep_with_next = True
        style.paragraph_format.keep_together = True

    command = doc.styles.add_style("Shortcut entry", WD_STYLE_TYPE.PARAGRAPH)
    command.base_style = normal
    command.paragraph_format.left_indent = Inches(0.17)
    command.paragraph_format.first_line_indent = Inches(-0.17)
    command.paragraph_format.space_after = Pt(1.4)
    command.paragraph_format.keep_together = True

    toc = doc.styles.add_style("Contents link", WD_STYLE_TYPE.PARAGRAPH)
    toc.base_style = normal
    toc.paragraph_format.left_indent = Inches(0.18)
    toc.paragraph_format.first_line_indent = Inches(-0.18)
    toc.paragraph_format.space_after = Pt(2)

    footer = sec.footer.paragraphs[0]
    footer.style = normal
    footer.alignment = 2
    footer.paragraph_format.space_after = Pt(0)
    add_page_number(footer)


def is_shortcut_entry(line: str) -> bool:
    if ": " not in line:
        return False
    key = line.split(": ", 1)[0]
    if len(key) > 90:
        return False
    return bool(re.match(r"^(?:Ctrl|Alt|Shift|F\d+|Enter|Escape|Delete|Tab|Space|Up|Down|Left|Right|Home|End)\b", key))


def rtf_escape(value: str) -> str:
    result: list[str] = []
    for char in value:
        if char in "\\{}":
            result.append("\\" + char)
        elif ord(char) < 128:
            result.append(char)
        else:
            for start in range(0, len(char.encode("utf-16-le")), 2):
                unit = int.from_bytes(char.encode("utf-16-le")[start:start + 2], "little")
                if unit >= 32768:
                    unit -= 65536
                result.append(f"\\u{unit}?")
    return "".join(result)


def build_rtf(lines: list[str], bookmarks: dict[str, str]) -> None:
    rtf: list[str] = [
        r"{\rtf1\ansi\ansicpg1252\uc1\deff0",
        r"{\fonttbl{\f0\fnil Arial;}}",
        r"{\colortbl;\red0\green0\blue0;}",
        r"{\stylesheet{\s0\f0\fs21 Normal;}{\s1\f0\b\fs36 Title;}{\s2\f0\b\fs28 Heading 1;}{\s3\f0\b\fs23 Heading 2;}{\s4\f0\fs21 Shortcut entry;}}",
        r"\paperw12240\paperh15840\margl1152\margr1152\margt1008\margb936",
        r"{\info{\title SpeakTab Windows Keyboard Shortcuts}{\author SpeakTab}{\operator SpeakTab}}",
        r"{\footer\pard\qr\f0\fs18 Page {\field{\*\fldinst PAGE}{\fldrslt 1}}\par}",
        "\n",
        r"\pard\s1\f0\fs36\b\sa80 SpeakTab Windows Keyboard Shortcuts\b0\par",
        "\n",
        r"\pard\s0\f0\fs21\sa68 " + rtf_escape(lines[0]) + r"\par",
        "\n",
    ]
    in_contents = False
    for line in lines[1:]:
        if not line.strip():
            continue
        if line == "Contents":
            in_contents = True
            rtf.append(r"\pard\s2\f0\fs28\b\sb300\sa120\keepn Contents\b0\par" + "\n")
            continue
        if line.startswith("- ") and in_contents:
            title = line[2:]
            target = bookmarks[title]
            field = (r'{\field{\*\fldinst HYPERLINK \\l "' + target +
                     r'"}{\fldrslt \ul ' + rtf_escape(title) + r"\ul0}}")
            rtf.append(r"\pard\s0\f0\fs21\li245\fi-245\sa40 " + field + r"\par" + "\n")
            continue
        if line.startswith("## "):
            in_contents = False
            title = line[3:]
            target = bookmarks[title]
            rtf.append(r"\pard\s2\f0\fs28\b\sb300\sa120\keepn " +
                       r"{\*\bkmkstart " + target + "}" + rtf_escape(title) +
                       r"{\*\bkmkend " + target + r"}\b0\par" + "\n")
            continue
        if line.startswith("### "):
            rtf.append(r"\pard\s3\f0\fs23\b\sb220\sa80\keepn " + rtf_escape(line[4:]) + r"\b0\par" + "\n")
            continue
        if is_shortcut_entry(line):
            key, action = line.split(": ", 1)
            rtf.append(r"\pard\s4\f0\fs21\li245\fi-245\sa28\b " +
                       rtf_escape(key + ":") + r"\b0  " + rtf_escape(action) + r"\par" + "\n")
        else:
            rtf.append(r"\pard\s0\f0\fs21\sa68 " + rtf_escape(line) + r"\par" + "\n")
    rtf.append("}")
    RTF_OUTPUT.write_text("".join(rtf), encoding="ascii")


def main() -> None:
    lines = SOURCE.read_text(encoding="utf-8-sig").splitlines()
    headings = [line[3:] for line in lines if line.startswith("## ")]
    bookmarks = {title: f"section_{i:03d}" for i, title in enumerate(headings, 1)}

    doc = Document()
    style_document(doc)
    doc.core_properties.title = "SpeakTab Windows Keyboard Shortcuts"
    doc.core_properties.subject = "Windows keyboard and menu command reference"
    doc.core_properties.author = "SpeakTab"
    doc.core_properties.last_modified_by = "SpeakTab"
    doc.core_properties.comments = "Windows keyboard and menu commands for SpeakTab."

    doc.add_paragraph("SpeakTab Windows Keyboard Shortcuts", style="Title")
    doc.add_paragraph(lines[0], style="Normal")
    in_contents = False
    keep_one_more = False
    next_bookmark = 1
    for line in lines[1:]:
        if not line.strip():
            continue
        if line == "Contents":
            doc.add_paragraph("Contents", style="Heading 1")
            in_contents = True
            continue
        if line.startswith("- ") and in_contents:
            title = line[2:]
            p = doc.add_paragraph(style="Contents link")
            add_internal_link(p, title, bookmarks[title])
            continue
        if line.startswith("## "):
            in_contents = False
            keep_one_more = False
            title = line[3:]
            p = doc.add_paragraph(title, style="Heading 1")
            set_bookmark(p, bookmarks[title], next_bookmark)
            next_bookmark += 1
            continue
        if line.startswith("### "):
            doc.add_paragraph(line[4:], style="Heading 2")
            keep_one_more = True
            continue
        if is_shortcut_entry(line):
            key, action = line.split(": ", 1)
            p = doc.add_paragraph(style="Shortcut entry")
            p.add_run(key + ":").bold = True
            p.add_run(" " + action)
        else:
            p = doc.add_paragraph(line, style="Normal")
        if keep_one_more:
            p.paragraph_format.keep_with_next = True
            keep_one_more = False

    doc.save(OUTPUT)
    build_rtf(lines, bookmarks)
    print(OUTPUT)
    print(RTF_OUTPUT)


if __name__ == "__main__":
    main()
