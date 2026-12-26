"""Read sprite import rectangles for preview rendering; never edits Unity assets."""
from pathlib import Path
import json
import re
import struct

here=Path(__file__).resolve().parent
repo=here.parents[3]
data={}
for name in ('seed','mirror','wolf','toad','lantern'):
    path=repo/'Assets/Resources/SGCreatures/Sheets'/f'{name}.png'
    width,height=struct.unpack('>II',path.read_bytes()[16:24])
    meta=path.with_suffix('.png.meta').read_text(encoding='utf-8')
    pattern=rf'name: {name}_00\s+rect:\s+serializedVersion: \d+\s+x: ([\d.]+)\s+y: ([\d.]+)\s+width: ([\d.]+)\s+height: ([\d.]+)'
    match=re.search(pattern,meta)
    assert match,name
    x,y,w,h=map(float,match.groups())
    data[name]={'url':f'../../../../Assets/Resources/SGCreatures/Sheets/{name}.png','tw':width,'th':height,'x':x,'y':height-y-h,'w':w,'h':h}
(here/'data.js').write_text('window.SG_ART='+json.dumps(data)+';\n',encoding='utf-8')
print('Prepared five real source sprites, no asset modification')
