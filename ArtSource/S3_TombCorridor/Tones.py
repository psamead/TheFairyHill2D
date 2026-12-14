"""Bake the R06 door, first step and hidden stone cues as mono PCM."""
import wave
from pathlib import Path
import numpy as np
rate=48000
out=Path('Assets/_Project/Audio/SFX')
def cue(name, tones, rubble=False):
    t=np.arange(2*rate)/rate
    signal=np.zeros_like(t)
    for hz,end,vol,decay,offset in tones:
        s=np.maximum(0,t-offset)
        phase=hz*s if hz==end else hz*decay/np.log(end/hz)*np.expm1(np.log(end/hz)*s/decay)
        signal+=vol*np.sin(2*np.pi*phase)*np.minimum(1,s/.009)*np.exp(-7*s/decay)
    if rubble:
        rng=np.random.default_rng(361)
        for delay,gain in [(0,.46),(.068,.23),(.16,.12),(.21,.09),(.35,.045)]:
            s=np.maximum(0,t-delay)
            grit=np.convolve(rng.standard_normal(len(s)),np.ones(13)/13,'same')
            signal+=gain*grit*np.minimum(1,s/.003)*np.exp(-11*s)
    with wave.open(str(out/('S3_'+name+'.wav')),'wb') as f:
        f.setparams((1,2,rate,0,'NONE',''))
        f.writeframes((signal.clip(-1,1)*32767).astype('<i2').tobytes())
cue("Door",[(138,35,.43,.8,0),(71,39,.27,1.2,.04),(202,61,.16,.32,.07)],True)
cue("Answer",[(246,370,.08,.75,0),(740,740,.05,1.3,.43),(1109,1110,.024,1.1,.46)])
cue("Stone",[(126,126,.15,.26,0),(348,348,.058,.62,0),(523,523,.03,.78,0)])
