"""Bake a brief filtered-air cue for the five cold flame arrivals."""
import wave
import numpy as np
sample_rate = 48000
t = np.arange(int(.34 * sample_rate)) / sample_rate
rng = np.random.default_rng(412)
noise = rng.normal(size=t.size)
def lowpass(length):
    w = np.hanning(length)
    return np.convolve(noise, w / w.sum(), mode="same")
air = lowpass(27) - lowpass(100)
body = np.sin(2*np.pi * (165*t + 230*t*t))
envelope = (1 - np.exp(-65*t)) * np.exp(-14*t) * np.minimum(1, (.34 - t) * 100)
with wave.open("Assets/_Project/Audio/SFX/S3_Ignition.wav", "wb") as output:
    output.setparams((1, 2, sample_rate, 0, "NONE", ""))
    output.writeframes(((.32*air + .05*body) * envelope * 32767).astype("<i2").tobytes())
