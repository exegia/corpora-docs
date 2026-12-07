class TaggedSection(Section):
    type: Literal["section"]

class TaggedBlock(Block):
    type: Literal["block"]

type Node = TaggedSection | TaggedBlock
