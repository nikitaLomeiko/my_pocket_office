from generate_bonus_icons import Canvas, OUTLINE

SKIN = "#f2c9a0"
SKIN_SHADE = "#d9a57a"
HAIR = "#5a3a24"
SHIRT = "#3b6fd1"
SHIRT_LIGHT = "#7fb2ff"
PANTS = "#3a3a44"
CASE = "#8a5a32"
CASE_LIGHT = "#b07a48"
CASE_DARK = "#5e3b20"
ARROW = "#3aa66a"
ARROW_LIGHT = "#7fd99a"


def draw():
    c = Canvas()

    c.ellipse(17, 11, 5, 5, SKIN)
    c.rect(13, 13, 21, 16, SKIN_SHADE)
    c.ellipse(17, 11, 5, 5, SKIN)
    c.rect(12, 5, 22, 8, HAIR)
    c.rect(12, 8, 13, 11, HAIR)
    c.put(15, 11, OUTLINE)
    c.put(19, 11, OUTLINE)

    c.rect(11, 18, 23, 31, SHIRT)
    c.rect(11, 18, 13, 31, SHIRT_LIGHT)
    c.rect(8, 19, 10, 29, SHIRT)
    c.rect(24, 19, 26, 27, SHIRT)
    c.rect(8, 30, 10, 31, SKIN)
    c.rect(12, 32, 16, 42, PANTS)
    c.rect(18, 32, 22, 42, PANTS)

    c.rect(23, 30, 35, 40, CASE)
    c.rect(23, 30, 35, 31, CASE_LIGHT)
    c.rect(23, 39, 35, 40, CASE_DARK)
    c.rect(27, 27, 31, 28, CASE_DARK)
    c.rect(27, 28, 27, 30, CASE_DARK)
    c.rect(31, 28, 31, 30, CASE_DARK)
    c.rect(28, 34, 30, 35, CASE_LIGHT)

    c.outline()

    c.rect(34, 13, 41, 16, ARROW)
    c.rect(34, 13, 41, 13, ARROW_LIGHT)
    for step in range(5):
        c.rect(40 + step, 10 + step, 40 + step, 19 - step, ARROW)

    c.outline()
    c.save("order_outsourcing.png")


if __name__ == "__main__":
    draw()
